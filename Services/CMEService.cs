using CME.Interfaces;
using CME.Model;
using CME.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CME.Services
{
    public class CMEService : ICMEService
    {
        private readonly IMongoCollection<CMEModel> _cmes;
        private readonly IWhatsAppNotificationService _whatsAppService;
        private readonly WhatsAppSettings _whatsAppSettings;
        private readonly ILogger<CMEService> _logger;

        public CMEService(
            IMongoClient client,
            IConfiguration configuration,
            IWhatsAppNotificationService whatsAppService,
            IOptions<WhatsAppSettings> whatsAppOptions,
            ILogger<CMEService> logger = null)
        {
            var databaseName = configuration["MongoDB:DatabaseName"];
            var database = client.GetDatabase(databaseName);

            _cmes = database.GetCollection<CMEModel>("cmes");
            _whatsAppService = whatsAppService;
            _whatsAppSettings = whatsAppOptions.Value;
            _logger = logger;
        }
        // ================= ADD CME =================
        public bool AddCME(CMEModel cmeEvent)
        {
            if (cmeEvent == null)
                throw new ArgumentNullException(nameof(cmeEvent));

            // 📅 CME Date Range Validation
            if (!ValidationUtils.IsValidCmeDateRange(cmeEvent.StartDate, cmeEvent.EndDate, out string dateError))
            {
                _logger?.LogWarning($"[CME SERVICE] AddCME failed: Invalid date range. {dateError}");
                throw new ArgumentException(dateError);
            }

            if (string.IsNullOrWhiteSpace(cmeEvent.CMEId))
                cmeEvent.CMEId = $"CME_{DateTime.UtcNow:yyyyMMddHHmmssfff}";

            // 🔍 Duplicate check (Business + ID)
            var isDuplicate = _cmes.Find(x =>
                x.CMEId == cmeEvent.CMEId ||
                (
                    x.Title == cmeEvent.Title &&
                    x.StartDate == cmeEvent.StartDate &&
                    x.Location.City == cmeEvent.Location.City
                )
            ).Any();

            if (isDuplicate)
                throw new Exception($"A CME with the same ID or event details already exists. {cmeEvent.CMEId}.{cmeEvent.Title}");

            try
            {

                _cmes.InsertOne(cmeEvent);

                // 🔔 Email after CME creation
                SendCMEEventEmail(cmeEvent, "Added");
                _ = SendCMEWhatsApp(cmeEvent, "Added");

                return true;
            }
            catch (MongoWriteException ex)
                when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                // MongoDB unique index safety net
                throw new Exception($"Duplicate CME detected. The CME ID already exists.{cmeEvent.CMEId}.{cmeEvent.Title}");
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to insert CME Event.", ex);
            }
        }


        // ================= DELETE CME =================
        public bool DeleteCME(string cmeId)
        {
            var filter = Builders<CMEModel>.Filter.Eq(c => c.CMEId, cmeId);
            var result = _cmes.DeleteOne(filter);
            return result.DeletedCount > 0;
        }

        // ================= GET ALL CME =================
        public IEnumerable<CMEModel> GetAllCME(
     string cmeId,
     string title,
     string speciality,
     string cmeCategories,
     DateTime? startDateFrom,
     DateTime? startDateTo,
     int? creditsMin,
     int? creditsMax,
     string address,
     string city,
     string state,
     string country,
     string zipCode,
     bool? isActive,
     string speakerNames,
     string speakerSpecialities,
     bool? isKeySpeaker,
     string organizerName,
     string organizerEmail
 )
        {
            var filter = Builders<CMEModel>.Filter.Empty;

            string[] Split(string v) =>
                string.IsNullOrWhiteSpace(v)
                    ? Array.Empty<string>()
                    : v.Split(',').Select(x => x.Trim()).ToArray();

            // ===== CME ID =====
            if (!string.IsNullOrWhiteSpace(cmeId))
                filter &= Builders<CMEModel>.Filter.Regex(
                    x => x.CMEId,
                    new MongoDB.Bson.BsonRegularExpression(cmeId, "i")
                );

            // ===== TITLE =====
            if (!string.IsNullOrWhiteSpace(title))
                filter &= Builders<CMEModel>.Filter.Regex(
                    x => x.Title,
                    new MongoDB.Bson.BsonRegularExpression(title, "i")
                );

            // ===== SPECIALITY =====
            var specialities = Split(speciality);
            if (specialities.Any())
                filter &= Builders<CMEModel>.Filter.AnyIn(x => x.Speciality, specialities);

            // ===== CME CATEGORIES =====
            var categories = Split(cmeCategories);
            if (categories.Any())
                filter &= Builders<CMEModel>.Filter.AnyIn(x => x.CMECategories, categories);

            // ===== DATE RANGE =====
            if (startDateFrom.HasValue)
                filter &= Builders<CMEModel>.Filter.Gte(x => x.StartDate, startDateFrom.Value.Date);

            if (startDateTo.HasValue)
                filter &= Builders<CMEModel>.Filter.Lte(x => x.StartDate, startDateTo.Value.Date);

            // ===== CREDITS RANGE =====
            if (creditsMin.HasValue)
                filter &= Builders<CMEModel>.Filter.Gte(x => x.Credits, creditsMin.Value);

            if (creditsMax.HasValue)
                filter &= Builders<CMEModel>.Filter.Lte(x => x.Credits, creditsMax.Value);

            // ===== LOCATION =====
            if (!string.IsNullOrWhiteSpace(address))
                filter &= Builders<CMEModel>.Filter.Regex(
                    "Location.Address",
                    new MongoDB.Bson.BsonRegularExpression(address, "i")
                );

            var cities = Split(city);
            if (cities.Any())
                filter &= Builders<CMEModel>.Filter.In("Location.City", cities);

            var states = Split(state);
            if (states.Any())
                filter &= Builders<CMEModel>.Filter.In("Location.State", states);

            if (!string.IsNullOrWhiteSpace(country))
                filter &= Builders<CMEModel>.Filter.Eq("Location.Country", country);

            if (!string.IsNullOrWhiteSpace(zipCode))
                filter &= Builders<CMEModel>.Filter.Eq("Location.ZipCode", zipCode);

            // ===== STATUS =====
            if (isActive.HasValue)
                filter &= Builders<CMEModel>.Filter.Eq(x => x.IsActive, isActive.Value);

            // =====================================================
            // 🔥 SPEAKER FILTERS (Schedule → Speakers)
            // =====================================================

            var spNames = Split(speakerNames);
            if (spNames.Any())
            {
                filter &= Builders<CMEModel>.Filter.ElemMatch(
                    x => x.Schedule,
                    Builders<Schedule>.Filter.ElemMatch(
                        s => s.Speaker,
                        Builders<Speaker>.Filter.In(sp => sp.Name, spNames)
                    )
                );
            }

            var spSpecs = Split(speakerSpecialities);
            if (spSpecs.Any())
            {
                filter &= Builders<CMEModel>.Filter.ElemMatch(
                    x => x.Schedule,
                    Builders<Schedule>.Filter.ElemMatch(
                        s => s.Speaker,
                        Builders<Speaker>.Filter.In(sp => sp.Speciality, spSpecs)
                    )
                );
            }

            if (isKeySpeaker.HasValue)
            {
                filter &= Builders<CMEModel>.Filter.ElemMatch(
                    x => x.Schedule,
                    Builders<Schedule>.Filter.ElemMatch(
                        s => s.Speaker,
                        Builders<Speaker>.Filter.Eq(sp => sp.IsKeySpeaker, isKeySpeaker.Value)
                    )
                );
            }

            // ===== ORGANIZER =====
            if (!string.IsNullOrWhiteSpace(organizerName))
                filter &= Builders<CMEModel>.Filter.Regex(
                    "Organizer.Organization",
                    new MongoDB.Bson.BsonRegularExpression(organizerName, "i")
                );

            if (!string.IsNullOrWhiteSpace(organizerEmail))
                filter &= Builders<CMEModel>.Filter.Eq(
                    "Organizer.Email", organizerEmail
                );

            return _cmes.Find(filter).SortBy(x => x.StartDate).ToList();
        }


        // ================= GET CME BY CME ID =================
        public CMEModel GetCMEByCmeId(string cmeId)
        {
            return _cmes
                .Find(c => c.CMEId == cmeId)
                .FirstOrDefault();
        }

        // ================= UPDATE CME =================
        public bool UpdateCME(string cmeId, CMEUpdateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(cmeId))
                throw new ArgumentException("CME ID is required.");

            var filter = Builders<CMEModel>.Filter.Eq(x => x.CMEId, cmeId);
            var updates = new List<UpdateDefinition<CMEModel>>();

            if (dto.Title != null)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.Title, dto.Title));

            if (dto.Description != null)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.Description, dto.Description));

            if (dto.StartDate.HasValue)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.StartDate, dto.StartDate.Value));

            if (dto.EndDate.HasValue)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.EndDate, dto.EndDate.Value));

            if (dto.StartTime != null)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.StartTime, dto.StartTime));

            if (dto.EndTime != null)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.EndTime, dto.EndTime));

            if (dto.Credits.HasValue)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.Credits, dto.Credits.Value));

            if (dto.TotalSeats.HasValue)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.TotalSeats, dto.TotalSeats.Value));

            if (dto.Location != null)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.Location, dto.Location));

            if (dto.RegistrationFees != null)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.RegistrationFees, dto.RegistrationFees));

            if (dto.CMECategories != null)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.CMECategories, dto.CMECategories));

            if (dto.Speciality != null)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.Speciality, dto.Speciality));

            // 🔥 REPLACE ENTIRE SCHEDULE (SPEAKERS INCLUDED)
            if (dto.Schedule != null)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.Schedule, dto.Schedule));

            if (dto.Organizer != null)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.Organizer, dto.Organizer));

            if (dto.Contact != null)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.Contact, dto.Contact));

            if (dto.PaymentDetails != null)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.PaymentDetails, dto.PaymentDetails));

            if (dto.IsActive.HasValue)
                updates.Add(Builders<CMEModel>.Update.Set(x => x.IsActive, dto.IsActive.Value));

            if (!updates.Any())
                throw new InvalidOperationException("No fields provided for update.");

            var update = Builders<CMEModel>.Update.Combine(updates);
            var result = _cmes.UpdateOne(filter, update);

            // ✅ FETCH UPDATED CME FOR EMAIL (IMPORTANT)
            var updatedCme = _cmes.Find(x => x.CMEId == cmeId).FirstOrDefault();

            if (updatedCme != null)
            {
                SendCMEEventEmail(updatedCme, "Updated");
                _ = SendCMEWhatsApp(updatedCme, "Updated");
            }

            return result.ModifiedCount > 0;
        }


        public bool IsDuplicateCME(CMEModel cme)
        {
            return _cmes.Find(x =>
                x.CMEId == cme.CMEId ||
                (
                    x.Title == cme.Title &&
                    x.StartDate == cme.StartDate &&
                    x.Location.City == cme.Location.City
                )
            ).Any();
        }
        public bool DeleteCME(string cmeId, out string deletedTitle)
        {
            deletedTitle = null;

            if (string.IsNullOrWhiteSpace(cmeId))
                throw new ArgumentException("CME ID is required.");

            // 🔍 Fetch CME before delete (for email data)
            var cme = _cmes.Find(x => x.CMEId == cmeId).FirstOrDefault();

            if (cme == null)
                return false;

            deletedTitle = cme.Title;

            var deleteResult = _cmes.DeleteOne(x => x.CMEId == cmeId);

            if (deleteResult.DeletedCount > 0)
            {
                // 🔔 Send deletion email
                SendCMEDeletedEmail(cme);
                _ = SendCMEWhatsApp(cme, "Deleted");
                return true;
            }

            return false;
        }

        private void SendCMEDeletedEmail(CMEModel cme)
        {
            if (cme == null) return;

            var subject = $"❌ CME Deleted: {cme.Title}";

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "EmailTemplates",
                "CMEEventDeleted.html"
            );

            var htmlBody = EmailTemplateHelper.LoadTemplate(
                templatePath,
                new Dictionary<string, string>
                {
            { "CME_TITLE", cme.Title },
            { "CME_ID", cme.CMEId },
            { "DELETED_ON", DateTime.UtcNow.ToString("dd MMM yyyy HH:mm") },
            { "CURRENT_YEAR", DateTime.UtcNow.Year.ToString() }
                }
            );

            EmailSender.SendEmail(subject, htmlBody);
        }

        public bool DeleteAllCMEs(out long deletedCount)
        {
            deletedCount = 0;

            try
            {
                var result = _cmes.DeleteMany(Builders<CMEModel>.Filter.Empty);
                deletedCount = result.DeletedCount;
                return deletedCount > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete all CME events.", ex);
            }
        }
        private void SendCMEEventEmail(CMEModel cme, string actionType)
        {
            var subject = $"📢 CME {actionType}: {cme.Title}";

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "EmailTemplates",
                "CMEEventNotification.html"
            );

            var htmlBody = EmailTemplateHelper.LoadTemplate(
                templatePath,
                new Dictionary<string, string>
                {
            { "ACTION_TITLE", $"CME {actionType}" },
            { "ACTION_TYPE", actionType.ToLower() },

            { "CME_TITLE", cme.Title },
            { "CME_ID", cme.CMEId },
            { "CME_CREDITS", cme.Credits.ToString() },
            { "REGISTERED_SEATS", cme.RegisteredSeats.ToString() },
            { "TOTAL_SEATS", cme.TotalSeats.ToString() },
            { "CME_STATUS", cme.IsActive ? "Active" : "Inactive" },

            { "START_DATE", cme.StartDate.ToString("dd MMM yyyy") },
            { "END_DATE", cme.EndDate.ToString("dd MMM yyyy") },
            { "START_TIME", cme.StartTime },
            { "END_TIME", cme.EndTime },

            {
                "CME_LOCATION",
                $"{cme.Location?.Address}, {cme.Location?.City}, {cme.Location?.State}, {cme.Location?.Country}"
            },

            { "ORGANIZER_NAME", cme.Organizer?.Organization ?? "N/A" },
            { "ORGANIZER_EMAIL", cme.Organizer?.Email ?? "N/A" },
            { "ORGANIZER_PHONE", cme.Organizer?.Phone ?? "N/A" },

            { "CONTACT_NAME", cme.Contact?.Name ?? "N/A" },
            { "CONTACT_PHONE", cme.Contact?.PhoneNumber ?? "N/A" },
            { "CONTACT_EMAIL", cme.Contact?.Email ?? "N/A" },

            // ✅ REQUIRED BY TEMPLATE FOOTER
            { "CURRENT_YEAR", DateTime.UtcNow.Year.ToString() }
                }
            );

            EmailSender.SendEmail(subject, htmlBody);
        }
        // ================= WHATSAPP NOTIFICATION =================
        private async Task SendCMEWhatsApp(CMEModel cme, string actionType)
        {
            if (cme == null ||
                _whatsAppSettings == null ||
                _whatsAppSettings.AdminMobileNumbers == null ||
                _whatsAppSettings.AdminMobileNumbers.Count == 0)
                return;

            string templateFile = null;

            switch (actionType)
            {
                case "Added":
                    templateFile = "CMEEventAdded.txt";
                    break;
                case "Updated":
                    templateFile = "CMEEventUpdated.txt";
                    break;
                case "Deleted":
                    templateFile = "CMEEventDeleted.txt";
                    break;
            }

            if (templateFile == null) return;

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "WhatsAppTemplates",
                templateFile
            );

            var message = WhatsAppTemplateHelper.LoadTemplate(
                templatePath,
                new Dictionary<string, string>
                {
                    { "CME_TITLE", cme.Title },
                    { "CME_ID", cme.CMEId },
                    { "START_DATE", cme.StartDate.ToString("dd MMM yyyy") },
                    { "END_DATE", cme.EndDate.ToString("dd MMM yyyy") },
                    { "START_TIME", cme.StartTime },
                    { "END_TIME", cme.EndTime },
                    { "CME_CREDITS", cme.Credits.ToString() },
                    { "TOTAL_SEATS", cme.TotalSeats.ToString() },
                    {
                        "CME_LOCATION",
                        cme.Location != null
                            ? cme.Location.City + ", " + cme.Location.State + ", " + cme.Location.Country
                            : string.Empty
                    },
                    { "ORGANIZER_NAME", cme.Organizer != null ? cme.Organizer.Organization : string.Empty },
                    { "ORGANIZER_EMAIL", cme.Organizer != null ? cme.Organizer.Email : string.Empty }
                }
            );

            foreach (var mobile in _whatsAppSettings.AdminMobileNumbers)
            {
                if (!string.IsNullOrWhiteSpace(mobile) && mobile.StartsWith("+"))
                {
                    await _whatsAppService.SendMessageAsync(mobile, message);
                }
            }
        }

    }
}
