using CME.Interfaces;
using CME.Model;
using CME.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CME.Services
{
    public class UserService : IUserService
    {
        private readonly IMongoCollection<User> _users;
        private readonly IWhatsAppNotificationService _whatsAppService;

        public UserService(
            IMongoClient client,
            IConfiguration configuration,
            IWhatsAppNotificationService whatsAppService)
        {
            var databaseName = configuration.GetValue<string>("MongoDb:DatabaseName");

            var database = client.GetDatabase(databaseName);
            _users = database.GetCollection<User>("users");

            _whatsAppService = whatsAppService
                ?? throw new ArgumentNullException(nameof(whatsAppService));
        }

        // ===============================
        // GET ALL USERS
        // ===============================
        public async Task<IEnumerable<User>> GetAll()
        {
            return await _users.Find(Builders<User>.Filter.Empty).ToListAsync();
        }

        // ===============================
        // GET USER (By Id / Email)
        // ===============================
        public async Task<User?> GetUser(string? id, string? email = null)
        {
            if (string.IsNullOrEmpty(id) && string.IsNullOrEmpty(email))
                throw new ArgumentException("Either id or email must be provided.");

            var filters = new List<FilterDefinition<User>>();

            if (!string.IsNullOrEmpty(id))
                filters.Add(Builders<User>.Filter.Eq(u => u.Id, id));

            if (!string.IsNullOrEmpty(email))
                filters.Add(Builders<User>.Filter.Eq(u => u.Email, email.ToLower()));

            var finalFilter = Builders<User>.Filter.And(filters);

            return await _users.Find(finalFilter).FirstOrDefaultAsync();
        }

        // ===============================
        // CHECK LOGIN
        // ===============================
        public async Task<User?> CheckLogin(UserLoginDto loginDto)
        {
            if (loginDto == null)
                throw new ArgumentNullException(nameof(loginDto));

            var email = loginDto.Email.ToLower();

            var user = await _users
                .Find(u => u.Email == email && u.IsActive)
                .FirstOrDefaultAsync();

            if (user == null)
                return null;

            // ⚠️ Replace with HASH verification in future
            return user.Password == loginDto.Password ? user : null;
        }

        // ===============================
        // CREATE USER (SIGNUP)
        // ===============================
        public async Task Create(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            user.Email = user.Email.ToLower();

            // 🔒 Duplicate Email Check
            var emailExists = await _users
                .Find(u => u.Email == user.Email)
                .AnyAsync();

            if (emailExists)
                throw new InvalidOperationException("Email already in use. Please use a different email address.");

            try
            {
                // ✅ FORCE DEFAULTS AT INSERT
                user.CreatedAt = DateTime.UtcNow;
                user.CreatedBy = user.Email + "(" + user.UserRole.ToString() + ")";              // or user.Email / AdminId
                user.UpdatedAt = null;
                user.UpdatedBy = null;

                await _users.InsertOneAsync(user);

                // 🔔 SEND SIGNUP EMAIL (HTML)
                SendUserSignupEmail(user);

                // 📲 WHATSAPP WELCOME
                await SendUserWelcomeWhatsApp(user);
            }
            catch (MongoWriteException ex)
            {
                throw new Exception("Failed to create user.", ex);
            }
        }

        // ===============================
        // UPDATE USER
        // ===============================
        public async Task Update(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            try
            {
                if (!string.IsNullOrWhiteSpace(user.Email))
                    user.Email = user.Email.ToLower().Trim();

                user.UpdatedAt = DateTime.UtcNow;
                user.UpdatedBy = user.Email + "(" + user.UserRole.ToString() + ")";

                var result = await _users.ReplaceOneAsync(
                    u => u.Id == user.Id,
                    user
                );

                if (result.MatchedCount == 0)
                    throw new KeyNotFoundException("User not found.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while updating user.", ex);
            }
        }

        // ===============================
        // DELETE USER
        // ===============================
        public async Task Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("User id is required.");

            var result = await _users.DeleteOneAsync(u => u.Id == id);

            if (result.DeletedCount == 0)
                throw new KeyNotFoundException("User not found.");
        }
        private void SendUserSignupEmail(User user)
        {
            var subject = "🎉 Welcome to CME Platform – Your Account Is Ready";

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "EmailTemplates",
                "UserSignupWelcome.html"
            );

            var fullName = $"{user.Prefix} {user.FirstName} {user.LastName}".Trim();

            var locationStr = string.Join(", ", new[] { user.City, user.State, user.Country }.Where(s => !string.IsNullOrWhiteSpace(s)));
            if (string.IsNullOrWhiteSpace(locationStr)) locationStr = "N/A";

            var htmlBody = EmailTemplateHelper.LoadTemplate(
                templatePath,
                new Dictionary<string, string>
                {
                    { "USER_NAME", string.IsNullOrWhiteSpace(fullName) ? user.Email : fullName },
                    { "USER_EMAIL", user.Email },
                    { "USER_MOBILE", string.IsNullOrWhiteSpace(user.Mobile) ? "N/A" : user.Mobile },
                    { "USER_ROLE", user.UserRole ?? "Doctor" },
                    { "USER_SPECIALIZATION", string.IsNullOrWhiteSpace(user.Specialization) ? "N/A" : user.Specialization },
                    { "USER_HOSPITAL", string.IsNullOrWhiteSpace(user.HospitalOrClinic) ? "N/A" : user.HospitalOrClinic },
                    { "USER_LICENSE", string.IsNullOrWhiteSpace(user.LicenseNumber) ? "N/A" : user.LicenseNumber },
                    { "USER_ORGANIZATION", string.IsNullOrWhiteSpace(user.OrganizationName) ? "N/A" : user.OrganizationName },
                    { "USER_LOCATION", locationStr },
                    { "ACCOUNT_STATUS", user.IsActive ? "Active" : "Pending Activation" },
                    { "CREATED_ON", user.CreatedAt.ToString("dd MMM yyyy hh:mm tt") },
                    { "CURRENT_YEAR", DateTime.UtcNow.Year.ToString() }
                }
            );

            EmailSender.SendEmail(subject, htmlBody);
        }
        // ===============================
        // WHATSAPP WELCOME MESSAGE
        // ===============================
        private async Task SendUserWelcomeWhatsApp(User user)
        {
            if (user == null)
                return;

            if (string.IsNullOrWhiteSpace(user.Mobile))
                return;

            // Ensure E.164 format
            if (!user.Mobile.StartsWith("+"))
                return;

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "WhatsAppTemplates",
                "UserWelcome.txt"
            );

            if (!File.Exists(templatePath))
                return;

            var fullName = $"{user.Prefix} {user.FirstName} {user.LastName}".Trim();

            var message = WhatsAppTemplateHelper.LoadTemplate(
                templatePath,
                new Dictionary<string, string>
                {
                    { "USER_NAME", string.IsNullOrWhiteSpace(fullName) ? "User" : fullName },
                    { "USER_EMAIL", user.Email },
                    { "USER_ROLE", user.UserRole },
                    { "ACCOUNT_STATUS", user.IsActive ? "Active" : "Pending Activation" },
                    { "CREATED_ON", user.CreatedAt.ToString("dd MMM yyyy hh:mm tt") }
                }
            );

            try
            {
                await _whatsAppService.SendMessageAsync(user.Mobile, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARNING] WhatsApp welcome message skipped or failed: {ex.Message}");
            }
        }
    }
}
