using CME.Interfaces;
using CME.Model;
using CME.Utilities;
using Microsoft.AspNetCore.Http;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CME.Services
{
    public class CMERegistrationService : ICMERegistrationService
    {
        private readonly IMongoCollection<CMERegistrationByUser> _registrations;
        private readonly IMongoCollection<CMEModel> _cmes;

        // ======================================================
        // FILE VALIDATION CONFIG
        // ======================================================
        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

        private static readonly HashSet<string> AllowedExtensions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                ".pdf", ".jpg", ".jpeg", ".png"
            };

        public CMERegistrationService(IMongoClient client, string databaseName)
        {
            var db = client.GetDatabase(databaseName);
            _registrations = db.GetCollection<CMERegistrationByUser>("cme_registration");
            _cmes = db.GetCollection<CMEModel>("cmes");
        }

        // ======================================================
        // REGISTER USER FOR CME
        // ======================================================
        public async Task<bool> RegisterUserForCME(CMERegistrationByUser registration)
        {
            if (registration == null)
                throw new ArgumentNullException(
                    nameof(registration),
                    "Registration failed | Request body is null.");

            if (string.IsNullOrWhiteSpace(registration.CMEId) ||
                string.IsNullOrWhiteSpace(registration.EmailId))
                throw new ArgumentException(
                    "Registration failed | CMEId or EmailId missing.");

            registration.EmailId = registration.EmailId.ToLower();
            registration.IsCMEAttended = false;

            var exists = await _registrations.Find(x =>
                x.CMEId == registration.CMEId &&
                x.EmailId == registration.EmailId
            ).AnyAsync();

            if (exists)
                throw new InvalidOperationException(
                    "Registration failed | User already registered.");

            if (!await IncrementRegisteredSeatsAsync(registration.CMEId))
                throw new InvalidOperationException(
                    "Registration failed | CME seats are full.");

            try
            {
                if (registration.PaymentDetails == null)
                    registration.PaymentDetails = new List<CMERegistrationPaymentDetails>();

                if (registration.CMECertificateDetails == null)
                    registration.CMECertificateDetails = new List<CMECertificateDetails>();

                await _registrations.InsertOneAsync(registration);

                var cme = await _cmes.Find(x => x.CMEId == registration.CMEId).FirstAsync();
                SendCMERegistrationEmail(registration, cme, registration.PaymentDetails.FirstOrDefault());

                return true;
            }
            catch
            {
                await RollbackSeatIncrement(registration.CMEId);
                throw;
            }
        }

        // ======================================================
        // GET REGISTRATIONS
        // ======================================================
        public async Task<List<CMERegistrationByUser>> GetCMERegistrationByUserByCME(
            string emailId = null,
            string cmeId = null)
        {
            var filters = new List<FilterDefinition<CMERegistrationByUser>>();

            if (!string.IsNullOrWhiteSpace(emailId))
                filters.Add(
                    Builders<CMERegistrationByUser>.Filter.Eq(
                        x => x.EmailId, emailId.ToLower()));

            if (!string.IsNullOrWhiteSpace(cmeId))
                filters.Add(
                    Builders<CMERegistrationByUser>.Filter.Eq(
                        x => x.CMEId, cmeId));

            var finalFilter = filters.Count > 0
                ? Builders<CMERegistrationByUser>.Filter.And(filters)
                : Builders<CMERegistrationByUser>.Filter.Empty;

            return await _registrations
                .Find(finalFilter)
                .SortByDescending(x => x.CreatedOn)
                .ToListAsync();
        }

        // ======================================================
        // UPDATE PAYMENT + ATTENDANCE
        // ======================================================
        public async Task<bool> UpdateStatusAndAttendance(UpdateCMEStatusDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(
                    nameof(dto),
                    "Update failed | Request body is null.");

            if (string.IsNullOrWhiteSpace(dto.CMEId) ||
                string.IsNullOrWhiteSpace(dto.EmailId))
                throw new ArgumentException(
                    $"Update failed | CMEId or EmailId missing. " +
                    $"CMEId: '{dto?.CMEId ?? "N/A"}', EmailId: '{dto?.EmailId ?? "N/A"}'.");

            dto.UpdatedBy = dto.UpdatedBy ?? "Admin";
            dto.EmailId = dto.EmailId.ToLower();

            // ======================================================
            // FILTER: Match CME + User + EXISTING payment record
            // ======================================================
            var filter = Builders<CMERegistrationByUser>.Filter.And(
                Builders<CMERegistrationByUser>.Filter.Eq(x => x.CMEId, dto.CMEId),
                Builders<CMERegistrationByUser>.Filter.Eq(x => x.EmailId, dto.EmailId),
                Builders<CMERegistrationByUser>.Filter.ElemMatch(
                    x => x.PaymentDetails, p => true) // ensures payment exists
            );

            // ======================================================
            // UPDATE: ONLY status + attendance + audit fields
            // ======================================================
            var update = Builders<CMERegistrationByUser>.Update
                .Set("paymentDetails.$.status", dto.PaymentStatus)
                .Set(x => x.IsCMEAttended, dto.IsCMEAttended)
                .Set(x => x.UpdatedOn, DateTime.UtcNow)
                .Set(x => x.UpdatedBy, dto.UpdatedBy ?? "System");

            var result = await _registrations.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
                throw new Exception(
                    $"Update failed | Registration or payment record not found. " +
                    $"CMEId: '{dto.CMEId}', EmailId: '{dto.EmailId}'.");

            if (result.ModifiedCount == 0)
                throw new Exception(
                    $"Update failed | No changes applied. " +
                    $"CMEId: '{dto.CMEId}', EmailId: '{dto.EmailId}'.");

            // ======================================================
            // SEND EMAIL NOTIFICATION
            // ======================================================
            var registration = await _registrations.Find(
                Builders<CMERegistrationByUser>.Filter.And(
                    Builders<CMERegistrationByUser>.Filter.Eq(x => x.CMEId, dto.CMEId),
                    Builders<CMERegistrationByUser>.Filter.Eq(x => x.EmailId, dto.EmailId)
                )).FirstAsync();

            SendRegistrationUpdateEmail(registration, dto);

            return true;
        }


        // ======================================================
        // UPLOAD CERTIFICATE ATTACHMENTS
        // ======================================================
        public async Task<bool> AddCertificateAttachmentsAsync(
            string cmeId,
            string emailId,
            string certificateNumber,
            IFormFileCollection files)
        {
            emailId = emailId.ToLower();

            if (files == null || files.Count == 0)
                throw new Exception("Upload failed | No files provided.");

            var filter = Builders<CMERegistrationByUser>.Filter.And(
                Builders<CMERegistrationByUser>.Filter.Eq(x => x.CMEId, cmeId),
                Builders<CMERegistrationByUser>.Filter.Eq(x => x.EmailId, emailId)
            );

            var registration = await _registrations.Find(filter).FirstOrDefaultAsync();
            if (registration == null)
                throw new Exception("Upload failed | Registration not found.");

            if (!registration.IsCMEAttended)
                throw new InvalidOperationException("Upload denied | CME not attended.");

            if (!IsPaymentConfirmed(registration))
                throw new InvalidOperationException("Upload denied | Payment not confirmed.");

            var certificate = registration.CMECertificateDetails
                .FirstOrDefault(c => c.CertificateNumber == certificateNumber);

            if (certificate == null)
                throw new Exception("Upload failed | Certificate not found.");

            if (certificate.Attachments == null)
                certificate.Attachments = new List<CMECertificateAttachment>();

            var uploadPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Uploads", "CME", cmeId, emailId);

            Directory.CreateDirectory(uploadPath);

            var savedFiles = new List<string>();

            try
            {
                foreach (var file in files)
                {
                    ValidateFile(file);

                    var uniqueName = Guid.NewGuid() + "_" + file.FileName;
                    var fullPath = Path.Combine(uploadPath, uniqueName);

                    using (var fs = new FileStream(fullPath, FileMode.Create))
                        await file.CopyToAsync(fs);

                    savedFiles.Add(fullPath);

                    certificate.Attachments.Add(new CMECertificateAttachment
                    {
                        FileName = uniqueName,
                        FileUrl = "/Uploads/CME/" + cmeId + "/" + emailId + "/" + uniqueName,
                        FileType = Path.GetExtension(file.FileName).TrimStart('.'),
                        FileSize = file.Length,
                        UploadedOn = DateTime.UtcNow
                    });
                }

                var update = Builders<CMERegistrationByUser>.Update
                    .Set(x => x.CMECertificateDetails, registration.CMECertificateDetails)
                    .Set(x => x.UpdatedOn, DateTime.UtcNow);

                await _registrations.UpdateOneAsync(filter, update);
                return true;
            }
            catch
            {
                foreach (var path in savedFiles)
                    if (File.Exists(path))
                        File.Delete(path);

                throw;
            }
        }

        // ======================================================
        // DELETE CERTIFICATE ATTACHMENT
        // ======================================================
        public async Task<bool> DeleteCertificateAttachmentAsync(
            string cmeId,
            string emailId,
            string certificateNumber,
            string fileName)
        {
            emailId = emailId.ToLower();

            var filter = Builders<CMERegistrationByUser>.Filter.And(
                Builders<CMERegistrationByUser>.Filter.Eq(x => x.CMEId, cmeId),
                Builders<CMERegistrationByUser>.Filter.Eq(x => x.EmailId, emailId)
            );

            var registration = await _registrations.Find(filter).FirstOrDefaultAsync();
            if (registration == null)
                throw new Exception("Delete failed | Registration not found.");

            if (!registration.IsCMEAttended || !IsPaymentConfirmed(registration))
                throw new InvalidOperationException("Delete denied | Conditions not met.");

            var certificate = registration.CMECertificateDetails
                .FirstOrDefault(c => c.CertificateNumber == certificateNumber);

            if (certificate == null)
                throw new Exception("Delete failed | Certificate not found.");

            var attachment = certificate.Attachments
                .FirstOrDefault(a => a.FileName == fileName);

            if (attachment == null)
                throw new Exception("Delete failed | Attachment not found.");

            var physicalPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                attachment.FileUrl.TrimStart('/')
                    .Replace("/", Path.DirectorySeparatorChar.ToString()));

            if (File.Exists(physicalPath))
                File.Delete(physicalPath);

            certificate.Attachments.Remove(attachment);

            var update = Builders<CMERegistrationByUser>.Update
                .Set(x => x.CMECertificateDetails, registration.CMECertificateDetails)
                .Set(x => x.UpdatedOn, DateTime.UtcNow);

            await _registrations.UpdateOneAsync(filter, update);
            return true;
        }

        // ======================================================
        // HELPERS
        // ======================================================
        private void ValidateFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new Exception("Invalid file.");

            if (file.Length > MaxFileSizeBytes)
                throw new Exception("File exceeds 5 MB.");

            var ext = Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(ext))
                throw new Exception("Invalid file type.");
        }

        private static bool IsPaymentConfirmed(CMERegistrationByUser reg)
        {
            return reg.PaymentDetails != null &&
                   reg.PaymentDetails.Any(p => p.Status == PaymentStatus.Confirmed);
        }

        // ======================================================
        // SEAT MANAGEMENT
        // ======================================================
        private async Task<bool> IncrementRegisteredSeatsAsync(string cmeId)
        {
            var filter = Builders<CMEModel>.Filter.And(
                Builders<CMEModel>.Filter.Eq(x => x.CMEId, cmeId),
                Builders<CMEModel>.Filter.Where(x => x.RegisteredSeats < x.TotalSeats)
            );

            var update = Builders<CMEModel>.Update.Inc(x => x.RegisteredSeats, 1);
            return (await _cmes.UpdateOneAsync(filter, update)).ModifiedCount == 1;
        }

        private async Task RollbackSeatIncrement(string cmeId)
        {
            await _cmes.UpdateOneAsync(
                Builders<CMEModel>.Filter.Eq(x => x.CMEId, cmeId),
                Builders<CMEModel>.Update.Inc(x => x.RegisteredSeats, -1));
        }

        // ======================================================
        // EMAILS
        // ======================================================
        private void SendCMERegistrationEmail(
     CMERegistrationByUser registration,
     CMEModel cme,
     CMERegistrationPaymentDetails payment)
        {
            var subject = $"✅ CME Registration Confirmed | {cme.Title}";

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "EmailTemplates",
                "CMERegistrationSuccess.html"
            );

            var htmlBody = EmailTemplateHelper.LoadTemplate(
                templatePath,
                new Dictionary<string, string>
                {
                    { "USER_EMAIL", registration.EmailId },
                    { "CME_TITLE", cme.Title },
                    { "CME_ID", cme.CMEId },
                    { "CME_CREDITS", cme.Credits.ToString() },
                    { "CME_DATE", cme.StartDate.ToString("dd MMM yyyy") },
                    { "CME_LOCATION", $"{cme.Location?.City}, {cme.Location?.State}" },

                    { "PAYMENT_AMOUNT", payment?.Amount.ToString("0.00") },
                    { "PAYMENT_STATUS", payment?.Status.ToString() },
                    { "TRANSACTION_ID", payment?.TransactionId },

                    { "ATTENDANCE_STATUS", registration.IsCMEAttended ? "Attended" : "Not Attended" },
                    { "REGISTERED_ON", registration.CreatedOn.ToString("dd MMM yyyy hh:mm tt") }
                }
            );

            EmailSender.SendEmail(subject, htmlBody);
        }
        private void SendRegistrationUpdateEmail(CMERegistrationByUser registration, UpdateCMEStatusDto dto)
        {
            var subject = "📢 CME Registration Status Updated";

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "EmailTemplates",
                "CMERegistrationUpdate.html"
            );

            var htmlBody = EmailTemplateHelper.LoadTemplate(
                templatePath,
                new Dictionary<string, string>
                {
            { "USER_EMAIL", registration.EmailId },
            { "CME_ID", registration.CMEId },
            { "PAYMENT_STATUS", dto.PaymentStatus.ToString() },
            { "TRANSACTION_ID", registration.PaymentDetails[0].TransactionId },
            { "PAYMENT_MODE", registration.PaymentDetails[0].ModeOfPayment},
            {
                "ATTENDANCE_STATUS",
                dto.IsCMEAttended ? "Attended" : "Not Attended"
            },
            {
                "UPDATED_ON",
                DateTime.UtcNow.ToString("dd MMM yyyy, hh:mm tt")
            },
            { "CURRENT_YEAR", DateTime.UtcNow.Year.ToString() }
                }
            );

            EmailSender.SendEmail(subject, htmlBody);
        }
    }
}
