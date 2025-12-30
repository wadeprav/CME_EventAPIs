using CME.Interfaces;
using CME.Model;
using CME.Utilities;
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

        public CMERegistrationService(IMongoClient client, string databaseName)
        {
            var db = client.GetDatabase(databaseName);

            _registrations = db.GetCollection<CMERegistrationByUser>("cme_registration");
            _cmes = db.GetCollection<CMEModel>("cmes");
        }

        // ======================================================
        // REGISTER USER FOR CME (ATOMIC + SAFE)
        // ======================================================
        public async Task<bool> RegisterUserForCME(CMERegistrationByUser registration)
        {
            if (registration == null)
                throw new ArgumentNullException(nameof(registration));

            if (string.IsNullOrEmpty(registration.CMEId) ||
                string.IsNullOrEmpty(registration.EmailId))
                throw new ArgumentException("CMEId and EmailId are required.");

            registration.EmailId = registration.EmailId.ToLower();

            // 🔒 HARD OVERRIDE — client value is ignored
            registration.IsCMEAttended = false;

            var alreadyRegistered = await _registrations.Find(x =>
                x.CMEId == registration.CMEId &&
                x.EmailId == registration.EmailId
            ).AnyAsync();

            if (alreadyRegistered)
                throw new InvalidOperationException("User already registered for this CME.");

            var seatReserved = await IncrementRegisteredSeatsAsync(registration.CMEId);
            if (!seatReserved)
                throw new InvalidOperationException("CME is full.");

            try
            {
                if (registration.PaymentDetails == null)
                    registration.PaymentDetails = new List<CMERegistrationPaymentDetails>();

                if (registration.CMECertificateDetails == null)
                    registration.CMECertificateDetails = new List<CMECertificateDetails>();

                registration.IsCMEAttended = false;

                await _registrations.InsertOneAsync(registration);

                // 🔔 Send confirmation email (IMPORTANT VALUES)
                var cme = await _cmes.Find(x => x.CMEId == registration.CMEId).FirstAsync();
                var payment = registration.PaymentDetails.FirstOrDefault();
                SendCMERegistrationEmail(registration, cme, payment);
                return true;
            }
            catch (MongoWriteException ex)
            {
                await RollbackSeatIncrement(registration.CMEId);
                throw new Exception("Failed to register user for CME.", ex);
            }
        }

        // ======================================================
        // GET REGISTRATIONS (BY EMAIL / CME)
        // ======================================================
        public async Task<List<CMERegistrationByUser>> GetCMERegistrationByUserByCME(
    string? emailId = null,
    string? cmeId = null)
        {
            var filters = new List<FilterDefinition<CMERegistrationByUser>>();

            if (!string.IsNullOrWhiteSpace(emailId))
            {
                filters.Add(
                    Builders<CMERegistrationByUser>.Filter.Eq(
                        x => x.EmailId, emailId.ToLower()
                    )
                );
            }

            if (!string.IsNullOrWhiteSpace(cmeId))
            {
                filters.Add(
                    Builders<CMERegistrationByUser>.Filter.Eq(
                        x => x.CMEId, cmeId
                    )
                );
            }

            // ✅ If no filters → return all documents
            var finalFilter = filters.Any()
                ? Builders<CMERegistrationByUser>.Filter.And(filters)
                : Builders<CMERegistrationByUser>.Filter.Empty;

            return await _registrations.Find(finalFilter).ToListAsync();
        }

        // ======================================================
        // ATOMIC +1 SEAT RESERVATION
        // ======================================================
        private async Task<bool> IncrementRegisteredSeatsAsync(string cmeId)
        {
            var filter = Builders<CMEModel>.Filter.And(
                Builders<CMEModel>.Filter.Eq(x => x.CMEId, cmeId),
                Builders<CMEModel>.Filter.Where(x => x.RegisteredSeats < x.TotalSeats)
            );

            var update = Builders<CMEModel>.Update.Inc(x => x.RegisteredSeats, 1);

            var result = await _cmes.UpdateOneAsync(filter, update);

            return result.ModifiedCount == 1;
        }

        // ======================================================
        // ROLLBACK (-1 SEAT)
        // ======================================================
        private async Task RollbackSeatIncrement(string cmeId)
        {
            var filter = Builders<CMEModel>.Filter.Eq(x => x.CMEId, cmeId);
            var update = Builders<CMEModel>.Update.Inc(x => x.RegisteredSeats, -1);

            await _cmes.UpdateOneAsync(filter, update);
        }
        public async Task<bool> UpdateStatusAndAttendance(UpdateCMEStatusDto dto)
        {
            try
            {
                var filter = Builders<CMERegistrationByUser>.Filter.And(
                        Builders<CMERegistrationByUser>.Filter.Eq(x => x.CMEId, dto.CMEId),
                        Builders<CMERegistrationByUser>.Filter.Eq(x => x.EmailId, dto.EmailId.ToLower())
                    );

                var update = Builders<CMERegistrationByUser>.Update
                    .Set("paymentDetails.$[p].status", dto.PaymentStatus)
                    .Set(x => x.IsCMEAttended, dto.IsCMEAttended)
                    .Set("updatedOn", DateTime.UtcNow);

                var options = new UpdateOptions
                {
                    ArrayFilters = new[]
                    {
                    new BsonDocumentArrayFilterDefinition<BsonDocument>(
                    new BsonDocument("p.transactionId", dto.TransactionId)
                    )
                }
                };

                var result = await _registrations.UpdateOneAsync(filter, update, options);
                if (result.ModifiedCount == 0)
                    return false;

                // ✅ Fetch updated registration
                var registration = await _registrations
                    .Find(filter)
                    .FirstOrDefaultAsync();

                if (registration != null)
                {
                    SendRegistrationUpdateEmail(registration, dto);
                }

                return true;
            }
            catch (MongoException mongoEx)
            {
                // 🔴 MongoDB specific error (network, write concern, etc.)
                // log mongoEx
                throw new Exception("Database error while updating CME status.", mongoEx);
            }
            catch (Exception ex)
            {
                // 🔴 Any other unexpected error
                // log ex
                throw new Exception("Failed to update CME status.", ex);
            }
        }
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
        private void SendRegistrationUpdateEmail(
    CMERegistrationByUser registration,
    UpdateCMEStatusDto dto)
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
            { "TRANSACTION_ID", dto.TransactionId },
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
