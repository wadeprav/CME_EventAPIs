using CME.Interfaces;
using CME.Model;
using CME.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CME.Services
{
    public class CMERegistrationService : ICMERegistrationService
    {
        private readonly IMongoCollection<CMERegistrationByUser> _registrations;
        private readonly IMongoCollection<User> _users;
        private readonly IMongoCollection<CMEModel> _cmes;
        private readonly IWhatsAppNotificationService _whatsAppService;
        private readonly ILogger<CMERegistrationService> _logger;

        // ======================================================
        // FILE VALIDATION CONFIG (C# 8 SAFE)
        // ======================================================
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;

        private static readonly HashSet<string> AllowedExtensions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                ".pdf", ".jpg", ".jpeg", ".png"
            };

        // ======================================================
        // CONSTRUCTOR
        // ======================================================
        public CMERegistrationService(
            IMongoClient client,
            IConfiguration configuration,
            IWhatsAppNotificationService whatsAppService,
            ILogger<CMERegistrationService> logger = null)
        {
            var databaseName = configuration.GetValue<string>("MongoDb:DatabaseName");
            var db = client.GetDatabase(databaseName);

            _registrations = db.GetCollection<CMERegistrationByUser>("cme_registration");
            _cmes = db.GetCollection<CMEModel>("cmes");
            _users = db.GetCollection<User>("users");

            _whatsAppService = whatsAppService
                ?? throw new ArgumentNullException(nameof(whatsAppService));
            _logger = logger;
        }

        // ======================================================
        // REGISTER USER FOR CME
        // ======================================================
        public async Task<bool> RegisterUserForCME(CMERegistrationByUser registration)
        {
            if (registration == null)
                throw new ArgumentNullException(nameof(registration));

            if (string.IsNullOrWhiteSpace(registration.CMEId) ||
                string.IsNullOrWhiteSpace(registration.EmailId))
                throw new ArgumentException("CMEId or EmailId missing.");

            var normalizedEmail = registration.EmailId.Trim().ToLower();
            registration.EmailId = normalizedEmail;
            registration.IsCMEAttended = false;

            var checkFilter = Builders<CMERegistrationByUser>.Filter.And(
                Builders<CMERegistrationByUser>.Filter.Eq(x => x.CMEId, registration.CMEId.Trim()),
                Builders<CMERegistrationByUser>.Filter.Regex(x => x.EmailId, new BsonRegularExpression($"^{Regex.Escape(normalizedEmail)}$", "i"))
            );

            var exists = await _registrations.Find(checkFilter).AnyAsync();

            if (exists)
                throw new InvalidOperationException("User is already registered for this CME.");

            if (!await IncrementRegisteredSeatsAsync(registration.CMEId))
                throw new InvalidOperationException("CME seats are full.");

            try
            {
                registration.PaymentDetails =
                    registration.PaymentDetails ?? new List<CMERegistrationPaymentDetails>();

                registration.CMECertificateDetails =
                    registration.CMECertificateDetails ?? new List<CMECertificateDetails>();

                await _registrations.InsertOneAsync(registration);

                var cme = await _cmes.Find(x => x.CMEId == registration.CMEId)
                                     .FirstOrDefaultAsync();

                if (cme != null)
                {
                    SendCMERegistrationEmail(
                        registration,
                        cme,
                        registration.PaymentDetails.FirstOrDefault());

                    await SendCMERegistrationWhatsApp(registration, cme, "Registered");
                }

                return true;
            }
            catch
            {
                await RollbackSeatIncrement(registration.CMEId);
                throw;
            }
        }

        // ======================================================
        // GET REGISTRATIONS (INTERFACE MATCH)
        // ======================================================
        public async Task<List<CMERegistrationByUser>> GetCMERegistrationByUserByCME(
            string? emailId,
            string? cmeId)
        {
            var filters = new List<FilterDefinition<CMERegistrationByUser>>();

            if (!string.IsNullOrWhiteSpace(emailId))
                filters.Add(Builders<CMERegistrationByUser>.Filter.Eq(
                    x => x.EmailId, emailId.ToLower()));

            if (!string.IsNullOrWhiteSpace(cmeId))
                filters.Add(Builders<CMERegistrationByUser>.Filter.Eq(
                    x => x.CMEId, cmeId));

            var finalFilter = filters.Count > 0
                ? Builders<CMERegistrationByUser>.Filter.And(filters)
                : Builders<CMERegistrationByUser>.Filter.Empty;

            var results = await _registrations
                .Find(finalFilter)
                .SortByDescending(x => x.CreatedOn)
                .ToListAsync();

            await PopulateUserDetailsAsync(results);

            return results;
        }

        // ======================================================
        // UPDATE PAYMENT + ATTENDANCE
        // ======================================================
        public async Task<CMERegistrationByUser> UpdateStatusAndAttendance(UpdateCMEStatusDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.CMEId) || string.IsNullOrWhiteSpace(dto.EmailId))
                throw new ArgumentException("CMEId and EmailId are required.");

            var normalizedEmail = dto.EmailId.Trim().ToLower();
            var cmeId = dto.CMEId.Trim();

            var filter = Builders<CMERegistrationByUser>.Filter.And(
                Builders<CMERegistrationByUser>.Filter.Eq(x => x.CMEId, cmeId),
                Builders<CMERegistrationByUser>.Filter.Regex(x => x.EmailId, new BsonRegularExpression($"^{Regex.Escape(normalizedEmail)}$", "i"))
            );

            var registrations = await _registrations.Find(filter).ToListAsync();

            if (registrations == null || !registrations.Any())
                throw new Exception($"Registration not found for CMEId: '{cmeId}', EmailId: '{normalizedEmail}'.");

            CMERegistrationByUser lastUpdatedRegistration = null;

            if (dto.IsCMEAttended.HasValue && dto.IsCMEAttended.Value)
            {
                var cmeEvent = await _cmes.Find(x => x.CMEId == cmeId).FirstOrDefaultAsync();
                if (cmeEvent != null)
                {
                    var today = DateTime.UtcNow.Date;
                    var cmeStartDate = cmeEvent.StartDate.Date;
                    if (today < cmeStartDate)
                    {
                        throw new InvalidOperationException($"Attendance cannot be marked before the CME event start date. CME Start Date is {cmeEvent.StartDate:dd-MMM-yyyy}.");
                    }
                }
            }

            foreach (var registration in registrations)
            {
                if (dto.IsCMEAttended.HasValue)
                {
                    registration.IsCMEAttended = dto.IsCMEAttended.Value;
                }

                registration.UpdatedOn = DateTime.UtcNow;
                registration.UpdatedBy = string.IsNullOrWhiteSpace(dto.UpdatedBy) ? "Admin" : dto.UpdatedBy;

                // Determine effective payment status from either dto.PaymentStatus OR dto.Status (string)
                PaymentStatus? effectivePaymentStatus = dto.PaymentStatus;
                if (!effectivePaymentStatus.HasValue && !string.IsNullOrWhiteSpace(dto.Status))
                {
                    if (Enum.TryParse<PaymentStatus>(dto.Status.Trim(), true, out var parsedStatus))
                    {
                        effectivePaymentStatus = parsedStatus;
                    }
                }

                if (effectivePaymentStatus.HasValue || !string.IsNullOrWhiteSpace(dto.ModeOfPayment) || !string.IsNullOrWhiteSpace(dto.TransactionId))
                {
                    registration.PaymentDetails = registration.PaymentDetails ?? new List<CMERegistrationPaymentDetails>();
                    var statusToSet = effectivePaymentStatus ?? PaymentStatus.Confirmed;

                    if (!registration.PaymentDetails.Any())
                    {
                        registration.PaymentDetails.Add(new CMERegistrationPaymentDetails
                        {
                            Status = statusToSet,
                            ModeOfPayment = string.IsNullOrWhiteSpace(dto.ModeOfPayment) ? "NetBanking" : dto.ModeOfPayment,
                            TransactionId = string.IsNullOrWhiteSpace(dto.TransactionId) ? $"TXN_UPD_{DateTime.UtcNow:yyyyMMddHHmmss}" : dto.TransactionId,
                            Amount = 0,
                            Date = DateTime.UtcNow
                        });
                    }
                    else
                    {
                        foreach (var payment in registration.PaymentDetails)
                        {
                            if (effectivePaymentStatus.HasValue)
                            {
                                payment.Status = effectivePaymentStatus.Value;
                            }
                            if (!string.IsNullOrWhiteSpace(dto.ModeOfPayment))
                            {
                                payment.ModeOfPayment = dto.ModeOfPayment;
                            }
                            if (!string.IsNullOrWhiteSpace(dto.TransactionId))
                            {
                                payment.TransactionId = dto.TransactionId;
                            }
                        }
                    }
                }

                var replaceFilter = Builders<CMERegistrationByUser>.Filter.Eq(x => x.Id, registration.Id);
                await _registrations.ReplaceOneAsync(replaceFilter, registration);
                lastUpdatedRegistration = registration;
            }

            if (lastUpdatedRegistration != null)
            {
                await PopulateUserDetailsAsync(new List<CMERegistrationByUser> { lastUpdatedRegistration });

                SendRegistrationUpdateEmail(lastUpdatedRegistration, dto);

                var cme = await _cmes.Find(x => x.CMEId == cmeId).FirstOrDefaultAsync();
                if (cme != null)
                {
                    await SendCMERegistrationWhatsApp(lastUpdatedRegistration, cme, "Updated");
                }
            }

            return lastUpdatedRegistration;
        }

        // ======================================================
        // ADD CERTIFICATE ATTACHMENTS (INTERFACE MATCH)
        // ======================================================
        public async Task<bool> AddCertificateAttachmentsAsync(
            string cmeId,
            string emailId,
            string certificateNumber,
            IFormFileCollection files)
        {
            emailId = emailId.ToLower();

            if (files == null || files.Count == 0)
                throw new Exception("No files provided.");

            var registration = await _registrations.Find(x =>
                x.CMEId == cmeId && x.EmailId == emailId
            ).FirstOrDefaultAsync();

            if (registration == null)
                throw new Exception("Registration not found.");

            if (!registration.IsCMEAttended || !IsPaymentConfirmed(registration))
                throw new InvalidOperationException("Conditions not met.");

            var certificate = registration.CMECertificateDetails
                .FirstOrDefault(c => c.CertificateNumber == certificateNumber);

            if (certificate == null)
                throw new Exception("Certificate not found.");

            certificate.Attachments =
                certificate.Attachments ?? new List<CMECertificateAttachment>();

            var uploadPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Uploads", "CME", cmeId, emailId);

            Directory.CreateDirectory(uploadPath);

            foreach (var file in files)
            {
                ValidateFile(file);

                var fileName = Guid.NewGuid() + "_" + file.FileName;
                var fullPath = Path.Combine(uploadPath, fileName);

                using (var fs = new FileStream(fullPath, FileMode.Create))
                    await file.CopyToAsync(fs);

                certificate.Attachments.Add(new CMECertificateAttachment
                {
                    FileName = fileName,
                    FileUrl = "/Uploads/CME/" + cmeId + "/" + emailId + "/" + fileName,
                    FileType = Path.GetExtension(file.FileName),
                    FileSize = file.Length,
                    UploadedOn = DateTime.UtcNow
                });
            }

            await _registrations.ReplaceOneAsync(
                x => x.CMEId == cmeId && x.EmailId == emailId,
                registration);

            return true;
        }

        // ======================================================
        // DELETE CERTIFICATE ATTACHMENT (INTERFACE MATCH)
        // ======================================================
        public async Task<bool> DeleteCertificateAttachmentAsync(
            string cmeId,
            string emailId,
            string certificateNumber,
            string fileName)
        {
            emailId = emailId.ToLower();

            var registration = await _registrations.Find(x =>
                x.CMEId == cmeId && x.EmailId == emailId
            ).FirstOrDefaultAsync();

            if (registration == null)
                throw new Exception("Registration not found.");

            var certificate = registration.CMECertificateDetails
                .FirstOrDefault(c => c.CertificateNumber == certificateNumber);

            if (certificate == null)
                throw new Exception("Certificate not found.");

            var attachment = certificate.Attachments
                .FirstOrDefault(a => a.FileName == fileName);

            if (attachment == null)
                throw new Exception("Attachment not found.");

            certificate.Attachments.Remove(attachment);

            await _registrations.ReplaceOneAsync(
                x => x.CMEId == cmeId && x.EmailId == emailId,
                registration);

            return true;
        }

        // ======================================================
        // FILE VALIDATION
        // ======================================================
        private void ValidateFile(IFormFile file)
        {
            if (!ValidationUtils.IsValidCertificateFile(file, out string fileError))
                throw new ArgumentException(fileError);
        }
        // ======================================================
        // WHATSAPP
        // ======================================================
        private async Task SendCMERegistrationWhatsApp(
            CMERegistrationByUser registration,
            CMEModel cme,
            string actionType)
        {
            var mobile = await GetUserMobileByEmailAsync(registration.EmailId);
            if (string.IsNullOrWhiteSpace(mobile))
                return;

            var templateFile =
                actionType == "Registered"
                ? "CMEEventRegistration.txt"
                : "CMEEventRegistrationUpdated.txt";

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "WhatsAppTemplates",
                templateFile);

            if (!File.Exists(templatePath))
                return;

            var message = WhatsAppTemplateHelper.LoadTemplate(
                templatePath,
                new Dictionary<string, string>
                {
                    { "CME_TITLE", cme.Title },
                    { "CME_ID", cme.CMEId },
                    { "CME_DATE", cme.StartDate.ToString("dd MMM yyyy") },
                    { "CME_LOCATION", cme.Location.ToString() },
                    { "ACTION_TYPE", actionType }
                });

            try
            {
                await _whatsAppService.SendMessageAsync(mobile, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARNING] WhatsApp notification skipped or failed: {ex.Message}");
            }
        }

        // ======================================================
        // HELPERS
        // ======================================================
        private async Task PopulateUserDetailsAsync(IEnumerable<CMERegistrationByUser> registrations)
        {
            if (registrations == null || !registrations.Any()) return;

            var emails = registrations
                .Where(r => r != null && !string.IsNullOrWhiteSpace(r.EmailId))
                .Select(r => r.EmailId.Trim().ToLower())
                .Distinct()
                .ToList();

            if (!emails.Any()) return;

            var regexFilters = emails.Select(e =>
                Builders<User>.Filter.Regex(u => u.Email, new BsonRegularExpression($"^{Regex.Escape(e)}$", "i"))
            ).ToList();

            var combinedFilter = Builders<User>.Filter.Or(regexFilters);
            var usersList = await _users.Find(combinedFilter).ToListAsync();
            var userDict = new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase);

            foreach (var user in usersList)
            {
                if (!string.IsNullOrWhiteSpace(user.Email) && !userDict.ContainsKey(user.Email))
                {
                    userDict[user.Email] = user;
                }
            }

            foreach (var reg in registrations)
            {
                if (reg == null || string.IsNullOrWhiteSpace(reg.EmailId)) continue;

                if (userDict.TryGetValue(reg.EmailId.Trim(), out var user))
                {
                    var prefixStr = string.IsNullOrWhiteSpace(user.Prefix) ? "" : user.Prefix.Trim() + " ";
                    var nameParts = new List<string>();
                    if (!string.IsNullOrWhiteSpace(user.FirstName)) nameParts.Add(user.FirstName.Trim());
                    if (!string.IsNullOrWhiteSpace(user.LastName)) nameParts.Add(user.LastName.Trim());
                    var combinedName = string.Join(" ", nameParts);
                    var fullName = string.IsNullOrWhiteSpace(combinedName)
                        ? user.Email
                        : $"{prefixStr}{combinedName}".Trim();

                    var phone = !string.IsNullOrWhiteSpace(user.Mobile) ? user.Mobile : "";

                    reg.UserDetails = new RegistrationUserDetails
                    {
                        FullName = fullName,
                        PhoneNumber = phone,
                        Mobile = phone,
                        Prefix = user.Prefix ?? "",
                        FirstName = user.FirstName ?? "",
                        LastName = user.LastName ?? "",
                        Email = user.Email ?? reg.EmailId,
                        Specialization = user.Specialization ?? "",
                        HospitalOrClinic = user.HospitalOrClinic ?? "",
                        LicenseNumber = user.LicenseNumber ?? "",
                        UserRole = user.UserRole ?? "",
                        City = user.City ?? "",
                        State = user.State ?? ""
                    };
                    reg.FullName = fullName;
                    reg.PhoneNumber = phone;
                }
                else
                {
                    var fallbackName = reg.EmailId;
                    reg.UserDetails = new RegistrationUserDetails
                    {
                        FullName = fallbackName,
                        PhoneNumber = "",
                        Mobile = "",
                        Email = reg.EmailId
                    };
                    reg.FullName = fallbackName;
                    reg.PhoneNumber = "";
                }
            }
        }

        private async Task<string> GetUserMobileByEmailAsync(string email)
        {
            var user = await _users.Find(u =>
                u.Email == email && u.IsActive
            ).FirstOrDefaultAsync();

            if (user == null || string.IsNullOrWhiteSpace(user.Mobile))
                return null;

            return user.Mobile.StartsWith("+") ? user.Mobile : null;
        }

        private static bool IsPaymentConfirmed(CMERegistrationByUser reg)
        {
            return reg.PaymentDetails != null &&
                   reg.PaymentDetails.Any(p => p.Status == PaymentStatus.Confirmed);
        }

        private async Task<bool> IncrementRegisteredSeatsAsync(string cmeId)
        {
            var filter = Builders<CMEModel>.Filter.And(
                Builders<CMEModel>.Filter.Eq(x => x.CMEId, cmeId),
                Builders<CMEModel>.Filter.Where(x => x.RegisteredSeats < x.TotalSeats)
            );

            return (await _cmes.UpdateOneAsync(
                filter,
                Builders<CMEModel>.Update.Inc(x => x.RegisteredSeats, 1)
            )).ModifiedCount == 1;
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
            try
            {
                var subject = "✅ CME Registration Confirmed | " + (cme?.Title ?? registration.CMEId);

                var templatePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "EmailTemplates",
                    "CMERegistrationSuccess.html"
                );

                var locationStr = cme?.Location != null ? cme.Location.ToString() : "Online / To Be Announced";
                var creditsStr = cme != null ? cme.Credits.ToString() : "N/A";
                var dateStr = cme != null ? $"{cme.StartDate:dd MMM yyyy} - {cme.EndDate:dd MMM yyyy}" : "N/A";

                var htmlBody = EmailTemplateHelper.LoadTemplate(
                    templatePath,
                    new Dictionary<string, string>
                    {
                        { "USER_EMAIL", registration.EmailId },
                        { "CME_TITLE", cme?.Title ?? registration.CMEId },
                        { "CME_ID", registration.CMEId },
                        { "CME_CREDITS", creditsStr },
                        { "CME_DATE", dateStr },
                        { "CME_LOCATION", locationStr },
                        { "PAYMENT_AMOUNT", payment != null ? payment.Amount.ToString("F2") : "0.00" },
                        { "PAYMENT_STATUS", payment != null ? payment.Status.ToString() : "Confirmed" },
                        { "TRANSACTION_ID", payment?.TransactionId ?? "N/A" },
                        { "PAYMENT_MODE", payment?.ModeOfPayment ?? "N/A" },
                        { "ATTENDANCE_STATUS", registration.IsCMEAttended ? "Attended" : "Registered (Pending Attendance)" },
                        { "REGISTERED_ON", DateTime.UtcNow.ToString("dd MMM yyyy hh:mm tt") },
                        { "CURRENT_YEAR", DateTime.UtcNow.Year.ToString() }
                    }
                );

                EmailSender.SendEmail(subject, htmlBody);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning($"[WARNING] Registration email notification skipped: {ex.Message}");
            }
        }

        private void SendRegistrationUpdateEmail(
            CMERegistrationByUser registration,
            UpdateCMEStatusDto dto)
        {
            try
            {
                var subject = "📢 CME Registration Updated | CME ID: " + dto.CMEId;

                var templatePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "EmailTemplates",
                    "CMERegistrationUpdate.html"
                );

                var htmlBody = EmailTemplateHelper.LoadTemplate(
                    templatePath,
                    new Dictionary<string, string>
                    {
                        { "USER_EMAIL", dto.EmailId },
                        { "CME_ID", dto.CMEId },
                        { "PAYMENT_STATUS", (dto.PaymentStatus?.ToString() ?? registration.PaymentDetails?.FirstOrDefault()?.Status.ToString() ?? "Confirmed") },
                        { "TRANSACTION_ID", registration.PaymentDetails?.FirstOrDefault()?.TransactionId ?? "N/A" },
                        { "PAYMENT_MODE", dto.ModeOfPayment ?? registration.PaymentDetails?.FirstOrDefault()?.ModeOfPayment ?? "N/A" },
                        { "ATTENDANCE_STATUS", registration.IsCMEAttended ? "Attended" : "Registered (Not Attended)" },
                        { "UPDATED_ON", DateTime.UtcNow.ToString("dd MMM yyyy hh:mm tt") },
                        { "CURRENT_YEAR", DateTime.UtcNow.Year.ToString() }
                    }
                );

                EmailSender.SendEmail(subject, htmlBody);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning($"[WARNING] Registration update email notification skipped: {ex.Message}");
            }
        }
    }
}
