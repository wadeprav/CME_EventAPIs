using CME.Interfaces;
using CME.Model;
using CME.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
        // 1. ADMIN USER CRUD OPERATIONS
        // ======================================================
        public async Task<User> CreateUserAsync(AdminCreateUserDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            var email = dto.Email.ToLower().Trim();

            _logger?.LogInformation($"[ADMIN SERVICE] Admin creating user account for Email: '{email}'.");

            var exists = await _users.Find(u => u.Email == email).AnyAsync();
            if (exists)
            {
                _logger?.LogWarning($"[ADMIN SERVICE] CreateUser failed: Email '{email}' already exists.");
                throw new InvalidOperationException("Email already in use.");
            }

            var user = new User
            {
                Email = email,
                Password = dto.Password,
                Prefix = dto.Prefix,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Mobile = dto.Mobile,
                UserRole = dto.UserRole ?? "Doctor",
                Organization = dto.UserRole == "Organizer",
                Specialization = dto.Specialization,
                HospitalOrClinic = dto.HospitalOrClinic,
                LicenseNumber = dto.LicenseNumber,
                OrganizationName = dto.OrganizationName,
                Address = dto.Address,
                City = dto.City,
                State = dto.State,
                Country = dto.Country,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(dto.AdminEmail) ? "Admin" : dto.AdminEmail
            };

            await _users.InsertOneAsync(user);
            _logger?.LogInformation($"[ADMIN SERVICE] User '{user.Email}' created by Admin with ID: '{user.Id}'.");

            SendAdminNotificationEmail(
                "USER_CREATED",
                $"Admin Action: User Account Created ({user.Email})",
                user.Email,
                dto.AdminEmail,
                new Dictionary<string, string>
                {
                    { "User ID", user.Id },
                    { "Email", user.Email },
                    { "Name", $"{user.Prefix} {user.FirstName} {user.LastName}" },
                    { "Role", user.UserRole },
                    { "Account Status", user.IsActive ? "Active" : "Pending Approval" },
                    { "Mobile", user.Mobile ?? "N/A" },
                    { "Specialization", user.Specialization ?? "N/A" },
                    { "City/State/Country", $"{user.City}, {user.State}, {user.Country}" }
                }
            );

            return user;
        }

        public async Task<User?> GetUserByIdAsync(string id)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Querying user by ID: '{id}'.");
            return await _users.Find(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync(string role = null, bool? isActive = null)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Querying all users. Role filter: '{role}', Active filter: '{isActive}'.");
            var filter = Builders<User>.Filter.Empty;

            if (!string.IsNullOrWhiteSpace(role))
                filter &= Builders<User>.Filter.Regex(u => u.UserRole, new MongoDB.Bson.BsonRegularExpression($"^{role}$", "i"));

            if (isActive.HasValue)
                filter &= Builders<User>.Filter.Eq(u => u.IsActive, isActive.Value);

            return await _users.Find(filter).ToListAsync();
        }

        public async Task<bool> UpdateUserAsync(string userId, AdminUpdateUserDto dto)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Admin updating user profile for ID: '{userId}'.");

            var existingUser = await _users.Find(u => u.Id == userId).FirstOrDefaultAsync();
            if (existingUser == null)
            {
                _logger?.LogWarning($"[ADMIN SERVICE] UpdateUser failed: User ID '{userId}' not found.");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(dto.Email)) existingUser.Email = dto.Email.ToLower().Trim();
            if (!string.IsNullOrWhiteSpace(dto.Prefix)) existingUser.Prefix = dto.Prefix;
            if (!string.IsNullOrWhiteSpace(dto.FirstName)) existingUser.FirstName = dto.FirstName;
            if (!string.IsNullOrWhiteSpace(dto.LastName)) existingUser.LastName = dto.LastName;
            if (!string.IsNullOrWhiteSpace(dto.Mobile)) existingUser.Mobile = dto.Mobile;
            if (!string.IsNullOrWhiteSpace(dto.UserRole)) existingUser.UserRole = dto.UserRole;
            if (!string.IsNullOrWhiteSpace(dto.Specialization)) existingUser.Specialization = dto.Specialization;
            if (!string.IsNullOrWhiteSpace(dto.HospitalOrClinic)) existingUser.HospitalOrClinic = dto.HospitalOrClinic;
            if (!string.IsNullOrWhiteSpace(dto.LicenseNumber)) existingUser.LicenseNumber = dto.LicenseNumber;
            if (!string.IsNullOrWhiteSpace(dto.OrganizationName)) existingUser.OrganizationName = dto.OrganizationName;
            if (!string.IsNullOrWhiteSpace(dto.City)) existingUser.City = dto.City;
            if (!string.IsNullOrWhiteSpace(dto.State)) existingUser.State = dto.State;
            if (!string.IsNullOrWhiteSpace(dto.Country)) existingUser.Country = dto.Country;
            if (dto.IsActive.HasValue) existingUser.IsActive = dto.IsActive.Value;

            existingUser.UpdatedAt = DateTime.UtcNow;
            existingUser.UpdatedBy = string.IsNullOrWhiteSpace(dto.AdminEmail) ? "Admin" : dto.AdminEmail;

            var result = await _users.ReplaceOneAsync(u => u.Id == userId, existingUser);

            if (result.MatchedCount > 0)
            {
                _logger?.LogInformation($"[ADMIN SERVICE] User ID '{userId}' updated successfully by Admin.");

                SendAdminNotificationEmail(
                    "USER_UPDATED",
                    $"Admin Action: User Account Updated ({existingUser.Email})",
                    existingUser.Email,
                    dto.AdminEmail,
                    new Dictionary<string, string>
                    {
                        { "User ID", existingUser.Id },
                        { "Email", existingUser.Email },
                        { "Name", $"{existingUser.Prefix} {existingUser.FirstName} {existingUser.LastName}" },
                        { "Role", existingUser.UserRole },
                        { "Account Status", existingUser.IsActive ? "Active" : "Inactive" }
                    }
                );
                return true;
            }

            return false;
        }

        public async Task<bool> DeleteUserAsync(string userId, string adminEmail)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Admin deleting user ID: '{userId}'.");

            var user = await _users.Find(u => u.Id == userId).FirstOrDefaultAsync();
            if (user == null) return false;

            var result = await _users.DeleteOneAsync(u => u.Id == userId);
            if (result.DeletedCount > 0)
            {
                _logger?.LogInformation($"[ADMIN SERVICE] User ID '{userId}' ({user.Email}) deleted by Admin.");

                SendAdminNotificationEmail(
                    "USER_DELETED",
                    $"Admin Action: User Account Deleted ({user.Email})",
                    user.Email,
                    adminEmail,
                    new Dictionary<string, string>
                    {
                        { "User ID", user.Id },
                        { "Email", user.Email },
                        { "Name", $"{user.Prefix} {user.FirstName} {user.LastName}" },
                        { "Deleted On", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
                    }
                );
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<User>> GetPendingUsersAsync()
        {
            _logger?.LogInformation("[ADMIN SERVICE] Querying pending approval users (IsActive = false).");
            return await _users.Find(u => u.IsActive == false).ToListAsync();
        }

        public async Task<bool> ActivateUserAsync(string userId, string adminEmail)
        {
            return await UpdateUserAsync(userId, new AdminUpdateUserDto { Id = userId, IsActive = true, AdminEmail = adminEmail });
        }

        public async Task<bool> DeactivateUserAsync(string userId, string adminEmail)
        {
            return await UpdateUserAsync(userId, new AdminUpdateUserDto { Id = userId, IsActive = false, AdminEmail = adminEmail });
        }

        public async Task<bool> UpdateUserRoleAsync(string userId, string newRole, string adminEmail)
        {
            return await UpdateUserAsync(userId, new AdminUpdateUserDto { Id = userId, UserRole = newRole, AdminEmail = adminEmail });
        }

        // ======================================================
        // 2. ADMIN CME EVENT CRUD OPERATIONS
        // ======================================================
        public async Task<CMEModel> CreateCMEAsync(CMEModel cmeEvent, string adminEmail)
        {
            if (cmeEvent == null) throw new ArgumentNullException(nameof(cmeEvent));
            if (string.IsNullOrWhiteSpace(cmeEvent.CMEId))
                cmeEvent.CMEId = $"CME_ADMIN_{DateTime.UtcNow:yyyyMMddHHmmssfff}";

            _logger?.LogInformation($"[ADMIN SERVICE] Admin creating CME Event. Title: '{cmeEvent.Title}', CMEId: '{cmeEvent.CMEId}'.");

            await _cmes.InsertOneAsync(cmeEvent);
            _logger?.LogInformation($"[ADMIN SERVICE] CME Event '{cmeEvent.CMEId}' created by Admin.");

            SendAdminNotificationEmail(
                "CME_CREATED",
                $"Admin Action: CME Event Created ({cmeEvent.Title})",
                cmeEvent.Organizer?.Email ?? adminEmail,
                adminEmail,
                new Dictionary<string, string>
                {
                    { "CME ID", cmeEvent.CMEId },
                    { "Title", cmeEvent.Title },
                    { "Credits", cmeEvent.Credits.ToString() },
                    { "Start Date", cmeEvent.StartDate.ToString("yyyy-MM-dd") },
                    { "Venue City", cmeEvent.Location?.City ?? "N/A" },
                    { "Total Seats", cmeEvent.TotalSeats.ToString() }
                }
            );

            return cmeEvent;
        }

        public async Task<CMEModel?> GetCMEByIdAsync(string cmeId)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Querying CME Event by ID: '{cmeId}'.");
            return await _cmes.Find(c => c.CMEId == cmeId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<CMEModel>> GetAllCMEsForAdminAsync()
        {
            _logger?.LogInformation("[ADMIN SERVICE] Querying all CMEs for Admin review.");
            return await _cmes.Find(Builders<CMEModel>.Filter.Empty).ToListAsync();
        }

        public async Task<bool> UpdateCMEAsync(string cmeId, CMEUpdateDTO dto, string adminEmail)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Admin updating CME Event ID: '{cmeId}'.");

            var filter = Builders<CMEModel>.Filter.Eq(c => c.CMEId, cmeId);
            var existingCme = await _cmes.Find(filter).FirstOrDefaultAsync();
            if (existingCme == null) return false;

            if (!string.IsNullOrWhiteSpace(dto.Title)) existingCme.Title = dto.Title;
            if (!string.IsNullOrWhiteSpace(dto.Description)) existingCme.Description = dto.Description;
            if (dto.Credits.HasValue) existingCme.Credits = dto.Credits.Value;
            if (dto.TotalSeats.HasValue) existingCme.TotalSeats = dto.TotalSeats.Value;

            var result = await _cmes.ReplaceOneAsync(filter, existingCme);
            if (result.MatchedCount > 0)
            {
                _logger?.LogInformation($"[ADMIN SERVICE] CME Event '{cmeId}' updated by Admin.");

                SendAdminNotificationEmail(
                    "CME_UPDATED",
                    $"Admin Action: CME Event Updated ({existingCme.Title})",
                    existingCme.Organizer?.Email ?? adminEmail,
                    adminEmail,
                    new Dictionary<string, string>
                    {
                        { "CME ID", existingCme.CMEId },
                        { "Title", existingCme.Title },
                        { "Credits", existingCme.Credits.ToString() },
                        { "Total Seats", existingCme.TotalSeats.ToString() }
                    }
                );
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteCMEAsync(string cmeId, string adminEmail)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Admin deleting CME Event ID: '{cmeId}'.");

            var filter = Builders<CMEModel>.Filter.Eq(c => c.CMEId, cmeId);
            var cme = await _cmes.Find(filter).FirstOrDefaultAsync();
            if (cme == null) return false;

            var result = await _cmes.DeleteOneAsync(filter);
            if (result.DeletedCount > 0)
            {
                _logger?.LogInformation($"[ADMIN SERVICE] CME Event '{cmeId}' deleted by Admin.");

                SendAdminNotificationEmail(
                    "CME_DELETED",
                    $"Admin Action: CME Event Deleted ({cme.Title})",
                    cme.Organizer?.Email ?? adminEmail,
                    adminEmail,
                    new Dictionary<string, string>
                    {
                        { "CME ID", cme.CMEId },
                        { "Title", cme.Title },
                        { "Deleted On", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
                    }
                );
                return true;
            }
            return false;
        }

        public async Task<bool> ToggleCMEStatusAsync(string cmeId, bool isActive, string adminEmail)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Setting active status for CME ID: '{cmeId}' to '{isActive}'.");

            var filter = Builders<CMEModel>.Filter.Eq(c => c.CMEId, cmeId);
            var update = Builders<CMEModel>.Update.Set(c => c.IsActive, isActive);

            var result = await _cmes.UpdateOneAsync(filter, update);
            return result.MatchedCount > 0;
        }

        // ======================================================
        // 3. ADMIN REGISTRATION CRUD OPERATIONS
        // ======================================================
        public async Task<CMERegistrationByUser> CreateRegistrationAsync(AdminCreateRegistrationDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            _logger?.LogInformation($"[ADMIN SERVICE] Admin creating registration for Email: '{dto.EmailId}', CMEId: '{dto.CMEId}'.");

            var reg = new CMERegistrationByUser
            {
                CMEId = dto.CMEId,
                EmailId = dto.EmailId.ToLower().Trim(),
                IsCMEAttended = dto.IsCMEAttended,
                CreatedBy = string.IsNullOrWhiteSpace(dto.AdminEmail) ? "Admin" : dto.AdminEmail,
                CreatedOn = DateTime.UtcNow,
                PaymentDetails = new List<CMERegistrationPaymentDetails>
                {
                    new CMERegistrationPaymentDetails
                    {
                        Amount = (decimal)dto.AmountPaid,
                        Date = DateTime.UtcNow,
                        Status = Enum.TryParse<PaymentStatus>(dto.PaymentStatus, true, out var pStatus) ? pStatus : PaymentStatus.Confirmed,
                        ModeOfPayment = dto.ModeOfPayment ?? "NetBanking",
                        TransactionId = string.IsNullOrWhiteSpace(dto.TransactionId) ? $"TXN_ADMIN_{DateTime.UtcNow:yyyyMMddHHmmss}" : dto.TransactionId
                    }
                }
            };

            await _registrations.InsertOneAsync(reg);
            _logger?.LogInformation($"[ADMIN SERVICE] CME Registration '{reg.Id}' created by Admin.");

            SendAdminNotificationEmail(
                "REGISTRATION_CREATED",
                $"Admin Action: CME Registration Created ({reg.CMEId})",
                reg.EmailId,
                dto.AdminEmail,
                new Dictionary<string, string>
                {
                    { "Registration ID", reg.Id },
                    { "CME ID", reg.CMEId },
                    { "User Email", reg.EmailId },
                    { "Payment Status", dto.PaymentStatus ?? "Confirmed" },
                    { "Attended", reg.IsCMEAttended ? "Yes" : "No" }
                }
            );

            return reg;
        }

        public async Task<CMERegistrationByUser?> GetRegistrationByIdAsync(string registrationId)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Querying CME Registration by ID: '{registrationId}'.");
            return await _registrations.Find(r => r.Id == registrationId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<CMERegistrationByUser>> GetAllRegistrationsAsync()
        {
            _logger?.LogInformation("[ADMIN SERVICE] Querying all CME registrations.");
            return await _registrations.Find(Builders<CMERegistrationByUser>.Filter.Empty).ToListAsync();
        }

        public async Task<bool> UpdateRegistrationAsync(string registrationId, AdminUpdateRegistrationDto dto)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Admin updating registration ID: '{registrationId}'.");

            var filter = Builders<CMERegistrationByUser>.Filter.Eq(r => r.Id, registrationId);
            var reg = await _registrations.Find(filter).FirstOrDefaultAsync();
            if (reg == null) return false;

            if (dto.IsCMEAttended.HasValue) reg.IsCMEAttended = dto.IsCMEAttended.Value;
            reg.UpdatedBy = string.IsNullOrWhiteSpace(dto.AdminEmail) ? "Admin" : dto.AdminEmail;
            reg.UpdatedOn = DateTime.UtcNow;

            if (!string.IsNullOrWhiteSpace(dto.PaymentStatus) && reg.PaymentDetails != null && reg.PaymentDetails.Any())
            {
                if (Enum.TryParse<PaymentStatus>(dto.PaymentStatus, true, out var parsedStatus))
                {
                    reg.PaymentDetails.First().Status = parsedStatus;
                }
                if (!string.IsNullOrWhiteSpace(dto.ModeOfPayment)) reg.PaymentDetails.First().ModeOfPayment = dto.ModeOfPayment;
                if (!string.IsNullOrWhiteSpace(dto.TransactionId)) reg.PaymentDetails.First().TransactionId = dto.TransactionId;
            }

            var result = await _registrations.ReplaceOneAsync(filter, reg);
            if (result.MatchedCount > 0)
            {
                _logger?.LogInformation($"[ADMIN SERVICE] Registration ID '{registrationId}' updated by Admin.");

                SendAdminNotificationEmail(
                    "REGISTRATION_UPDATED",
                    $"Admin Action: CME Registration Updated ({reg.CMEId})",
                    reg.EmailId,
                    dto.AdminEmail,
                    new Dictionary<string, string>
                    {
                        { "Registration ID", reg.Id },
                        { "CME ID", reg.CMEId },
                        { "User Email", reg.EmailId },
                        { "Attended", reg.IsCMEAttended ? "Yes" : "No" }
                    }
                );
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteRegistrationAsync(string registrationId, string adminEmail)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Admin deleting registration ID: '{registrationId}'.");

            var filter = Builders<CMERegistrationByUser>.Filter.Eq(r => r.Id, registrationId);
            var reg = await _registrations.Find(filter).FirstOrDefaultAsync();
            if (reg == null) return false;

            var result = await _registrations.DeleteOneAsync(filter);
            if (result.DeletedCount > 0)
            {
                _logger?.LogInformation($"[ADMIN SERVICE] Registration ID '{registrationId}' deleted by Admin.");

                SendAdminNotificationEmail(
                    "REGISTRATION_DELETED",
                    $"Admin Action: CME Registration Deleted ({reg.CMEId})",
                    reg.EmailId,
                    adminEmail,
                    new Dictionary<string, string>
                    {
                        { "Registration ID", reg.Id },
                        { "CME ID", reg.CMEId },
                        { "User Email", reg.EmailId },
                        { "Deleted On", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
                    }
                );
                return true;
            }
            return false;
        }

        // ======================================================
        // LOGS MANAGEMENT (ADMIN)
        // ======================================================
        public Task<IEnumerable<string>> GetLogFilesAsync()
        {
            _logger?.LogInformation("[ADMIN SERVICE] Listing application text log files in logs directory.");
            try
            {
                var logsDirectory = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
                if (!System.IO.Directory.Exists(logsDirectory))
                    return Task.FromResult<IEnumerable<string>>(new List<string>());

                var files = System.IO.Directory.GetFiles(logsDirectory, "*.txt")
                    .Select(System.IO.Path.GetFileName)
                    .OrderByDescending(f => f)
                    .ToList();

                return Task.FromResult<IEnumerable<string>>(files);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "[ADMIN SERVICE] Failed to list log files.");
                return Task.FromResult<IEnumerable<string>>(new List<string>());
            }
        }

        public Task<string?> ReadLogFileAsync(string fileName)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Reading log file: '{fileName}'.");
            if (string.IsNullOrWhiteSpace(fileName)) return Task.FromResult<string?>(null);

            try
            {
                var safeFileName = System.IO.Path.GetFileName(fileName);
                var filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", safeFileName);

                if (!System.IO.File.Exists(filePath))
                {
                    _logger?.LogWarning($"[ADMIN SERVICE] Log file '{safeFileName}' not found at path '{filePath}'.");
                    return Task.FromResult<string?>(null);
                }

                var content = System.IO.File.ReadAllText(filePath);
                return Task.FromResult<string?>(content);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"[ADMIN SERVICE] Error reading log file '{fileName}'.");
                return Task.FromResult<string?>(null);
            }
        }

        // ======================================================
        // ADMIN OPERATION EMAIL NOTIFICATION SENDER
        // ======================================================
        private static void SendAdminNotificationEmail(
            string operationType,
            string subject,
            string targetEmail,
            string adminEmail,
            Dictionary<string, string> details)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("<div style='font-family:Arial,sans-serif; background-color:#f4f6f8; padding:25px;'>");
                sb.AppendLine("<div style='max-width:600px; margin:auto; background:#ffffff; border-radius:8px; padding:25px; box-shadow:0 4px 12px rgba(0,0,0,0.08);'>");
                sb.AppendLine($"<h2 style='color:#0d6efd;'>🛠️ Admin Operation Audit Notification</h2>");
                sb.AppendLine($"<p>An administrative action (<strong>{operationType}</strong>) was executed by <strong>{adminEmail ?? "System Admin"}</strong> on <strong>{DateTime.UtcNow:dd MMM yyyy hh:mm tt} UTC</strong>.</p>");
                sb.AppendLine("<table style='width:100%; border-collapse:collapse; margin-top:15px;'>");

                foreach (var kvp in details)
                {
                    sb.AppendLine($"<tr style='border-bottom:1px solid #e9ecef;'>");
                    sb.AppendLine($"  <td style='padding:8px; font-weight:bold; color:#495057; width:35%;'>{kvp.Key}</td>");
                    sb.AppendLine($"  <td style='padding:8px; color:#212529;'>{kvp.Value}</td>");
                    sb.AppendLine($"</tr>");
                }

                sb.AppendLine("</table>");
                sb.AppendLine("<p style='margin-top:20px; font-size:12px; color:#6c757d;'>CME Management Platform — Administrative Operations Log</p>");
                sb.AppendLine("</div></div>");

                EmailSender.SendEmail(subject, sb.ToString());
            }
            catch
            {
                // Fallback to prevent email gateway notice from blocking DB transaction
            }
        }
    }
}
