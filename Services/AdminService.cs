using CME.Interfaces;
using CME.Model;
using CME.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CME.Services
{
    public class AdminService : IAdminService
    {
        private readonly IMongoCollection<User> _users;
        private readonly IMongoCollection<CMEModel> _cmes;
        private readonly IMongoCollection<CMERegistrationByUser> _registrations;
        private readonly ILogger<AdminService> _logger;

        public AdminService(
            IMongoClient client,
            IConfiguration configuration,
            ILogger<AdminService> logger = null)
        {
            var databaseName = configuration.GetValue<string>("MongoDb:DatabaseName");
            var db = client.GetDatabase(databaseName);

            _users = db.GetCollection<User>("users");
            _cmes = db.GetCollection<CMEModel>("cmes");
            _registrations = db.GetCollection<CMERegistrationByUser>("cme_registration");
            _logger = logger;
        }

        // ======================================================
        // DASHBOARD SUMMARY
        // ======================================================
        public async Task<AdminDashboardSummaryDto> GetDashboardSummaryAsync()
        {
            _logger?.LogInformation("[ADMIN SERVICE] Generating system-wide dashboard metrics summary.");

            var totalUsers = await _users.CountDocumentsAsync(Builders<User>.Filter.Empty);
            var activeUsers = await _users.CountDocumentsAsync(u => u.IsActive == true);
            var pendingUsers = await _users.CountDocumentsAsync(u => u.IsActive == false);

            var totalDoctors = await _users.CountDocumentsAsync(u => u.UserRole == "Doctor");
            var totalOrganizers = await _users.CountDocumentsAsync(u => u.UserRole == "Organizer");
            var totalAdmins = await _users.CountDocumentsAsync(u => u.UserRole == "Admin");

            var totalCMEs = await _cmes.CountDocumentsAsync(Builders<CMEModel>.Filter.Empty);
            var activeCMEs = await _cmes.CountDocumentsAsync(c => c.IsActive == true);

            var totalRegistrations = await _registrations.CountDocumentsAsync(Builders<CMERegistrationByUser>.Filter.Empty);

            var attendedRegistrations = await _registrations
                .Find(r => r.IsCMEAttended == true)
                .ToListAsync();

            long totalCredits = 0;
            if (attendedRegistrations.Any())
            {
                var registeredCmeIds = attendedRegistrations.Select(r => r.CMEId).Distinct().ToList();
                var cmeList = await _cmes.Find(c => registeredCmeIds.Contains(c.CMEId)).ToListAsync();
                var cmeCreditDict = cmeList.ToDictionary(c => c.CMEId, c => c.Credits);

                foreach (var reg in attendedRegistrations)
                {
                    if (cmeCreditDict.TryGetValue(reg.CMEId, out var credits))
                    {
                        totalCredits += credits;
                    }
                }
            }

            return new AdminDashboardSummaryDto
            {
                TotalUsers = totalUsers,
                ActiveUsers = activeUsers,
                PendingUsers = pendingUsers,
                TotalDoctors = totalDoctors,
                TotalOrganizers = totalOrganizers,
                TotalAdmins = totalAdmins,
                TotalCMEs = totalCMEs,
                ActiveCMEs = activeCMEs,
                TotalRegistrations = totalRegistrations,
                TotalCreditsIssued = totalCredits
            };
        }

        // ======================================================
        // GET PENDING APPROVAL USERS
        // ======================================================
        public async Task<IEnumerable<User>> GetPendingUsersAsync()
        {
            _logger?.LogInformation("[ADMIN SERVICE] Querying pending approval users (IsActive = false).");
            return await _users.Find(u => u.IsActive == false).ToListAsync();
        }

        // ======================================================
        // GET USERS BY ROLE
        // ======================================================
        public async Task<IEnumerable<User>> GetUsersByRoleAsync(string role)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Querying users by role: '{role}'.");
            if (string.IsNullOrWhiteSpace(role))
                return await _users.Find(Builders<User>.Filter.Empty).ToListAsync();

            var filter = Builders<User>.Filter.Regex(
                u => u.UserRole,
                new MongoDB.Bson.BsonRegularExpression($"^{role}$", "i")
            );

            return await _users.Find(filter).ToListAsync();
        }

        // ======================================================
        // ACTIVATE USER
        // ======================================================
        public async Task<bool> ActivateUserAsync(string userId, string adminEmail)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Activating user account ID: '{userId}' by Admin: '{adminEmail}'.");

            var filter = Builders<User>.Filter.Eq(u => u.Id, userId);
            var update = Builders<User>.Update
                .Set(u => u.IsActive, true)
                .Set(u => u.UpdatedAt, DateTime.UtcNow)
                .Set(u => u.UpdatedBy, string.IsNullOrWhiteSpace(adminEmail) ? "Admin" : adminEmail);

            var result = await _users.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
            {
                _logger?.LogWarning($"[ADMIN SERVICE] ActivateUser failed: User ID '{userId}' not found.");
                return false;
            }

            _logger?.LogInformation($"[ADMIN SERVICE] User ID '{userId}' successfully activated.");
            return true;
        }

        // ======================================================
        // DEACTIVATE USER
        // ======================================================
        public async Task<bool> DeactivateUserAsync(string userId, string adminEmail)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Deactivating user account ID: '{userId}' by Admin: '{adminEmail}'.");

            var filter = Builders<User>.Filter.Eq(u => u.Id, userId);
            var update = Builders<User>.Update
                .Set(u => u.IsActive, false)
                .Set(u => u.UpdatedAt, DateTime.UtcNow)
                .Set(u => u.UpdatedBy, string.IsNullOrWhiteSpace(adminEmail) ? "Admin" : adminEmail);

            var result = await _users.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
            {
                _logger?.LogWarning($"[ADMIN SERVICE] DeactivateUser failed: User ID '{userId}' not found.");
                return false;
            }

            _logger?.LogInformation($"[ADMIN SERVICE] User ID '{userId}' successfully deactivated.");
            return true;
        }

        // ======================================================
        // UPDATE USER ROLE
        // ======================================================
        public async Task<bool> UpdateUserRoleAsync(string userId, string newRole, string adminEmail)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Updating user role for User ID: '{userId}' to '{newRole}' by Admin: '{adminEmail}'.");

            var filter = Builders<User>.Filter.Eq(u => u.Id, userId);
            var update = Builders<User>.Update
                .Set(u => u.UserRole, newRole)
                .Set(u => u.UpdatedAt, DateTime.UtcNow)
                .Set(u => u.UpdatedBy, string.IsNullOrWhiteSpace(adminEmail) ? "Admin" : adminEmail);

            var result = await _users.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
            {
                _logger?.LogWarning($"[ADMIN SERVICE] UpdateUserRole failed: User ID '{userId}' not found.");
                return false;
            }

            _logger?.LogInformation($"[ADMIN SERVICE] User ID '{userId}' role updated to '{newRole}' successfully.");
            return true;
        }

        // ======================================================
        // GET ALL CMEs FOR ADMIN REVIEW
        // ======================================================
        public async Task<IEnumerable<CMEModel>> GetAllCMEsForAdminAsync()
        {
            _logger?.LogInformation("[ADMIN SERVICE] Querying all CMEs (active and inactive) for Admin review.");
            return await _cmes.Find(Builders<CMEModel>.Filter.Empty).ToListAsync();
        }

        // ======================================================
        // TOGGLE CME ACTIVE STATUS
        // ======================================================
        public async Task<bool> ToggleCMEStatusAsync(string cmeId, bool isActive, string adminEmail)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Setting active status for CME ID: '{cmeId}' to '{isActive}' by Admin: '{adminEmail}'.");

            var filter = Builders<CMEModel>.Filter.Eq(c => c.CMEId, cmeId);
            var update = Builders<CMEModel>.Update.Set(c => c.IsActive, isActive);

            var result = await _cmes.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
            {
                _logger?.LogWarning($"[ADMIN SERVICE] ToggleCMEStatus failed: CME ID '{cmeId}' not found.");
                return false;
            }

            _logger?.LogInformation($"[ADMIN SERVICE] CME ID '{cmeId}' active status set to '{isActive}' successfully.");
            return true;
        }

        // ======================================================
        // GET ALL CME REGISTRATIONS
        // ======================================================
        public async Task<IEnumerable<CMERegistrationByUser>> GetAllRegistrationsAsync()
        {
            _logger?.LogInformation("[ADMIN SERVICE] Querying all CME registrations across platform for Admin oversight.");
            return await _registrations.Find(Builders<CMERegistrationByUser>.Filter.Empty).ToListAsync();
        }
    }
}
