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
    public class UserService : IUserService
    {
        private readonly IMongoCollection<User> _users;
        private readonly IWhatsAppNotificationService _whatsAppService;
        private readonly ILogger<UserService> _logger;

        public UserService(
            IMongoClient client,
            IConfiguration configuration,
            IWhatsAppNotificationService whatsAppService,
            ILogger<UserService> logger = null)
        {
            var databaseName = configuration.GetValue<string>("MongoDb:DatabaseName");
            var database = client.GetDatabase(databaseName);
            _users = database.GetCollection<User>("users");

            _whatsAppService = whatsAppService
                ?? throw new ArgumentNullException(nameof(whatsAppService));
            _logger = logger;
        }

        // ===============================
        // GET ALL USERS
        // ===============================
        public async Task<IEnumerable<User>> GetAll()
        {
            _logger?.LogInformation("[USER SERVICE] Querying all user records from MongoDB.");
            return await _users.Find(Builders<User>.Filter.Empty).ToListAsync();
        }

        // ===============================
        // GET USER (By Id / Email)
        // ===============================
        public async Task<User?> GetUser(string? id, string? email = null)
        {
            _logger?.LogInformation($"[USER SERVICE] GetUser lookup. ID: '{id}', Email: '{email}'.");

            if (string.IsNullOrEmpty(id) && string.IsNullOrEmpty(email))
                throw new ArgumentException("Either id or email must be provided.");

            var filters = new List<FilterDefinition<User>>();

            if (!string.IsNullOrEmpty(id))
            {
                filters.Add(Builders<User>.Filter.Eq(u => u.Id, id));
            }

            if (!string.IsNullOrEmpty(email))
            {
                filters.Add(Builders<User>.Filter.Eq(u => u.Email, email.ToLower()));
            }

            var combinedFilter = Builders<User>.Filter.And(filters);
            var user = await _users.Find(combinedFilter).FirstOrDefaultAsync();

            if (user == null)
            {
                _logger?.LogInformation($"[USER SERVICE] GetUser: User record not found for ID: '{id}', Email: '{email}'.");
            }

            return user;
        }

        // ===============================
        // CHECK LOGIN
        // ===============================
        public async Task<User?> CheckLogin(UserLoginDto loginDto)
        {
            if (loginDto == null)
                throw new ArgumentNullException(nameof(loginDto));

            var email = loginDto.Email?.ToLower()?.Trim();
            _logger?.LogInformation($"[USER SERVICE] CheckLogin for Email: '{email}'.");

            var user = await _users
                .Find(u => u.Email == email && u.IsActive)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                _logger?.LogWarning($"[USER SERVICE] CheckLogin failed: Account for Email '{email}' not found or inactive.");
                return null;
            }

            if (user.Password != loginDto.Password)
            {
                _logger?.LogWarning($"[USER SERVICE] CheckLogin failed: Password mismatch for Email '{email}'.");
                return null;
            }

            _logger?.LogInformation($"[USER SERVICE] CheckLogin succeeded for Email: '{email}', User ID: '{user.Id}'.");
            return user;
        }

        // ===============================
        // CREATE USER (SIGNUP)
        // ===============================
        public async Task Create(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            user.Email = user.Email.ToLower().Trim();
            _logger?.LogInformation($"[USER SERVICE] Executing User Create/Signup for Email: '{user.Email}'.");

            // 🔒 Password Policy Validation
            if (!ValidationUtils.IsValidPassword(user.Password, out string pwdError))
            {
                _logger?.LogWarning($"[USER SERVICE] Create failed: Invalid password format for '{user.Email}'. Error: {pwdError}");
                throw new ArgumentException(pwdError);
            }

            // 📱 Mobile Phone E.164 Format Validation
            if (!ValidationUtils.IsValidE164Phone(user.Mobile))
            {
                _logger?.LogWarning($"[USER SERVICE] Create failed: Invalid E.164 mobile phone '{user.Mobile}'.");
                throw new ArgumentException("Mobile number must be in E.164 format (e.g. +919876543210).");
            }

            // 🔒 Duplicate Email Check
            var emailExists = await _users
                .Find(u => u.Email == user.Email)
                .AnyAsync();

            if (emailExists)
            {
                _logger?.LogWarning($"[USER SERVICE] Create failed: Duplicate Email '{user.Email}' already in use.");
                throw new InvalidOperationException("Email already in use. Please use a different email address.");
            }

            try
            {
                // ✅ FORCE DEFAULTS AT INSERT
                user.CreatedAt = DateTime.UtcNow;
                user.CreatedBy = user.Email + "(" + (user.UserRole ?? "Doctor") + ")";
                user.UpdatedAt = null;
                user.UpdatedBy = null;

                await _users.InsertOneAsync(user);
                _logger?.LogInformation($"[USER SERVICE] User document inserted successfully in MongoDB. Assigned ID: '{user.Id}'.");

                // 🔔 SEND SIGNUP EMAIL (HTML)
                SendUserSignupEmail(user);

                // 📲 WHATSAPP WELCOME
                await SendUserWelcomeWhatsApp(user);
            }
            catch (MongoWriteException ex)
            {
                _logger?.LogError(ex, $"[USER SERVICE] MongoWriteException on User Create for Email '{user.Email}': {ex.Message}");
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

            _logger?.LogInformation($"[USER SERVICE] Executing User Update for User ID: '{user.Id}', Email: '{user.Email}'.");

            try
            {
                if (!string.IsNullOrWhiteSpace(user.Email))
                    user.Email = user.Email.ToLower().Trim();

                user.UpdatedAt = DateTime.UtcNow;
                user.UpdatedBy = user.Email + "(" + (user.UserRole ?? "Doctor") + ")";

                var result = await _users.ReplaceOneAsync(
                    u => u.Id == user.Id,
                    user
                );

                if (result.MatchedCount == 0)
                {
                    _logger?.LogWarning($"[USER SERVICE] Update failed: User ID '{user.Id}' not found in MongoDB.");
                    throw new KeyNotFoundException("User not found.");
                }

                _logger?.LogInformation($"[USER SERVICE] User ID '{user.Id}' updated successfully in MongoDB.");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"[USER SERVICE] Exception on User Update for User ID '{user.Id}': {ex.Message}");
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

            _logger?.LogInformation($"[USER SERVICE] Deleting user record for ID: '{id}'.");
            var result = await _users.DeleteOneAsync(u => u.Id == id);

            if (result.DeletedCount == 0)
            {
                _logger?.LogWarning($"[USER SERVICE] Delete failed: User ID '{id}' not found in MongoDB.");
                throw new KeyNotFoundException("User not found.");
            }

            _logger?.LogInformation($"[USER SERVICE] User ID '{id}' deleted successfully from MongoDB.");
        }

        private void SendUserSignupEmail(User user)
        {
            _logger?.LogInformation($"[USER SERVICE] Generating signup email for User Email: '{user.Email}'.");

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
            _logger?.LogInformation($"[USER SERVICE] Signup email dispatched to Email: '{user.Email}'.");
        }

        // ===============================
        // WHATSAPP WELCOME MESSAGE
        // ===============================
        private async Task SendUserWelcomeWhatsApp(User user)
        {
            if (user == null || string.IsNullOrWhiteSpace(user.Mobile))
                return;

            if (!user.Mobile.StartsWith("+"))
            {
                _logger?.LogInformation($"[USER SERVICE] WhatsApp welcome message skipped: Mobile number '{user.Mobile}' is not in E.164 format.");
                return;
            }

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "WhatsAppTemplates",
                "UserWelcome.txt"
            );

            if (!File.Exists(templatePath))
            {
                _logger?.LogWarning($"[USER SERVICE] WhatsApp template file not found at path: {templatePath}");
                return;
            }

            var fullName = $"{user.Prefix} {user.FirstName} {user.LastName}".Trim();

            var message = WhatsAppTemplateHelper.LoadTemplate(
                templatePath,
                new Dictionary<string, string>
                {
                    { "USER_NAME", string.IsNullOrWhiteSpace(fullName) ? "User" : fullName },
                    { "USER_EMAIL", user.Email },
                    { "USER_ROLE", user.UserRole ?? "Doctor" },
                    { "ACCOUNT_STATUS", user.IsActive ? "Active" : "Pending Activation" },
                    { "CREATED_ON", user.CreatedAt.ToString("dd MMM yyyy hh:mm tt") }
                }
            );

            try
            {
                await _whatsAppService.SendMessageAsync(user.Mobile, message);
                _logger?.LogInformation($"[USER SERVICE] WhatsApp welcome message sent to Mobile: '{user.Mobile}'.");
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, $"[USER SERVICE] WhatsApp welcome message notice for Mobile '{user.Mobile}': {ex.Message}");
            }
        }
    }
}
