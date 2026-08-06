using CME.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Interfaces
{
    public interface IAdminService
    {
        // ================= DASHBOARD & STATS =================
        Task<AdminDashboardSummaryDto> GetDashboardSummaryAsync();

        // ================= USER CRUD (ADMIN) =================
        Task<User> CreateUserAsync(AdminCreateUserDto dto);
        Task<User?> GetUserByIdAsync(string id);
        Task<IEnumerable<User>> GetAllUsersAsync(string role = null, bool? isActive = null);
        Task<bool> UpdateUserAsync(string userId, AdminUpdateUserDto dto);
        Task<bool> DeleteUserAsync(string userId, string adminEmail);
        Task<IEnumerable<User>> GetPendingUsersAsync();
        Task<bool> ActivateUserAsync(string userId, string adminEmail);
        Task<bool> DeactivateUserAsync(string userId, string adminEmail);
        Task<bool> UpdateUserRoleAsync(string userId, string newRole, string adminEmail);

        // ================= CME EVENT CRUD (ADMIN) =================
        Task<CMEModel> CreateCMEAsync(CMEModel cmeEvent, string adminEmail);
        Task<CMEModel?> GetCMEByIdAsync(string cmeId);
        Task<IEnumerable<CMEModel>> GetAllCMEsForAdminAsync();
        Task<bool> UpdateCMEAsync(string cmeId, CMEUpdateDTO dto, string adminEmail);
        Task<bool> DeleteCMEAsync(string cmeId, string adminEmail);
        Task<bool> ToggleCMEStatusAsync(string cmeId, bool isActive, string adminEmail);

        // ================= REGISTRATION CRUD (ADMIN) =================
        Task<CMERegistrationByUser> CreateRegistrationAsync(AdminCreateRegistrationDto dto);
        Task<CMERegistrationByUser?> GetRegistrationByIdAsync(string registrationId);
        Task<IEnumerable<CMERegistrationByUser>> GetAllRegistrationsAsync();
        Task<bool> UpdateRegistrationAsync(string registrationId, AdminUpdateRegistrationDto dto);
        Task<bool> DeleteRegistrationAsync(string registrationId, string adminEmail);

        // ================= LOGS MANAGEMENT (ADMIN) =================
        Task<IEnumerable<string>> GetLogFilesAsync();
        Task<string?> ReadLogFileAsync(string fileName);
    }
}
