using CME.Interfaces;
using CME.Model;
using CME.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

            // 🔒 Password Policy Validation
            if (!ValidationUtils.IsValidPassword(dto.Password, out string pwdError))
            {
                _logger?.LogWarning($"[ADMIN SERVICE] CreateUser failed: Password validation error. {pwdError}");
                throw new ArgumentException(pwdError);
            }

            // 📱 E.164 Phone Format Validation
            if (!ValidationUtils.IsValidE164Phone(dto.Mobile))
            {
                _logger?.LogWarning($"[ADMIN SERVICE] CreateUser failed: Invalid E.164 mobile '{dto.Mobile}'.");
                throw new ArgumentException("Mobile number must be in E.164 format (e.g. +919876543210).");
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

            SendEmailNotification(
                $"Admin Action: User Account Created ({user.Email})",
                EmailTemplates.BuildAdminUserCreateEmail(user, dto.AdminEmail)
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

                SendEmailNotification(
                    $"Admin Action: User Account Updated ({existingUser.Email})",
                    EmailTemplates.BuildAdminUserUpdateEmail(existingUser, dto.AdminEmail)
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

                SendEmailNotification(
                    $"Admin Action: User Account Deleted ({user.Email})",
                    EmailTemplates.BuildAdminUserDeleteEmail(user, adminEmail)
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

            // 📅 Date Range Validation
            if (!ValidationUtils.IsValidCmeDateRange(cmeEvent.StartDate, cmeEvent.EndDate, out string dateError))
            {
                _logger?.LogWarning($"[ADMIN SERVICE] CreateCME failed: {dateError}");
                throw new ArgumentException(dateError);
            }

            if (string.IsNullOrWhiteSpace(cmeEvent.CMEId))
                cmeEvent.CMEId = $"CME_ADMIN_{DateTime.UtcNow:yyyyMMddHHmmssfff}";

            _logger?.LogInformation($"[ADMIN SERVICE] Admin creating CME Event. Title: '{cmeEvent.Title}', CMEId: '{cmeEvent.CMEId}'.");

            await _cmes.InsertOneAsync(cmeEvent);
            _logger?.LogInformation($"[ADMIN SERVICE] CME Event '{cmeEvent.CMEId}' created by Admin.");

            SendEmailNotification(
                $"Admin Action: CME Event Created ({cmeEvent.Title})",
                EmailTemplates.BuildAdminCmeCreateEmail(cmeEvent, adminEmail)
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

                SendEmailNotification(
                    $"Admin Action: CME Event Updated ({existingCme.Title})",
                    EmailTemplates.BuildAdminCmeUpdateEmail(existingCme, adminEmail)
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

                SendEmailNotification(
                    $"Admin Action: CME Event Deleted ({cme.Title})",
                    EmailTemplates.BuildAdminCmeDeleteEmail(cme, adminEmail)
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
            await PopulateUserDetailsAsync(new List<CMERegistrationByUser> { reg });
            _logger?.LogInformation($"[ADMIN SERVICE] CME Registration '{reg.Id}' created by Admin.");

            SendEmailNotification(
                $"Admin Action: CME Registration Created ({reg.CMEId})",
                EmailTemplates.BuildAdminRegistrationCreateEmail(reg, dto.AdminEmail)
            );

            return reg;
        }

        public async Task<CMERegistrationByUser?> GetRegistrationByIdAsync(string registrationId)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Querying CME Registration by ID: '{registrationId}'.");
            var reg = await _registrations.Find(r => r.Id == registrationId).FirstOrDefaultAsync();
            if (reg != null)
            {
                await PopulateUserDetailsAsync(new List<CMERegistrationByUser> { reg });
            }
            return reg;
        }

        public async Task<IEnumerable<CMERegistrationByUser>> GetAllRegistrationsAsync()
        {
            _logger?.LogInformation("[ADMIN SERVICE] Querying all CME registrations.");
            var list = await _registrations.Find(Builders<CMERegistrationByUser>.Filter.Empty).ToListAsync();
            await PopulateUserDetailsAsync(list);
            return list;
        }

        public async Task<bool> UpdateRegistrationAsync(string registrationId, AdminUpdateRegistrationDto dto)
        {
            _logger?.LogInformation($"[ADMIN SERVICE] Admin updating registration ID: '{registrationId}'.");

            var filter = Builders<CMERegistrationByUser>.Filter.Eq(r => r.Id, registrationId);
            var reg = await _registrations.Find(filter).FirstOrDefaultAsync();
            if (reg == null) return false;

            if (dto.IsCMEAttended.HasValue && dto.IsCMEAttended.Value)
            {
                var cmeEvent = await _cmes.Find(x => x.CMEId == reg.CMEId).FirstOrDefaultAsync();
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

            if (dto.IsCMEAttended.HasValue) reg.IsCMEAttended = dto.IsCMEAttended.Value;
            reg.UpdatedBy = string.IsNullOrWhiteSpace(dto.AdminEmail) ? "Admin" : dto.AdminEmail;
            reg.UpdatedOn = DateTime.UtcNow;

            var targetStatusStr = !string.IsNullOrWhiteSpace(dto.PaymentStatus) ? dto.PaymentStatus : dto.Status;
            if (!string.IsNullOrWhiteSpace(targetStatusStr))
            {
                reg.PaymentDetails = reg.PaymentDetails ?? new List<CMERegistrationPaymentDetails>();

                PaymentStatus parsedStatus = PaymentStatus.Confirmed;
                if (Enum.TryParse<PaymentStatus>(targetStatusStr, true, out var status))
                {
                    parsedStatus = status;
                }

                if (!reg.PaymentDetails.Any())
                {
                    reg.PaymentDetails.Add(new CMERegistrationPaymentDetails
                    {
                        Status = parsedStatus,
                        ModeOfPayment = string.IsNullOrWhiteSpace(dto.ModeOfPayment) ? "UPI" : dto.ModeOfPayment,
                        TransactionId = string.IsNullOrWhiteSpace(dto.TransactionId) ? $"TXN_ADMIN_{DateTime.UtcNow:yyyyMMddHHmmss}" : dto.TransactionId,
                        Amount = 0,
                        Date = DateTime.UtcNow
                    });
                }
                else
                {
                    foreach (var p in reg.PaymentDetails)
                    {
                        p.Status = parsedStatus;
                        if (!string.IsNullOrWhiteSpace(dto.ModeOfPayment)) p.ModeOfPayment = dto.ModeOfPayment;
                        if (!string.IsNullOrWhiteSpace(dto.TransactionId)) p.TransactionId = dto.TransactionId;
                    }
                }
            }

            var result = await _registrations.ReplaceOneAsync(filter, reg);
            if (result.MatchedCount > 0)
            {
                _logger?.LogInformation($"[ADMIN SERVICE] Registration ID '{registrationId}' updated by Admin.");

                SendEmailNotification(
                    $"Admin Action: CME Registration Updated ({reg.CMEId})",
                    EmailTemplates.BuildAdminRegistrationUpdateEmail(reg, dto.AdminEmail)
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

                SendEmailNotification(
                    $"Admin Action: CME Registration Deleted ({reg.CMEId})",
                    EmailTemplates.BuildAdminRegistrationDeleteEmail(reg, adminEmail)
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

        // ======================================================
        // ADMIN OPERATION EMAIL NOTIFICATION SENDER
        // ======================================================
        private static void SendEmailNotification(string subject, string bodyHtml)
        {
            try
            {
                AppFileLogger.LogDetail("EMAIL_DISPATCH", subject, $"Sending rich HTML admin notification email.");
                EmailSender.SendEmail(subject, bodyHtml);
            }
            catch (Exception ex)
            {
                AppFileLogger.LogDetail("EMAIL_ERROR", $"Failed to send email: {subject}", ex.Message, ex);
            }
        }
    }
}
