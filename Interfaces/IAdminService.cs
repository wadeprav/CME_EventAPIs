using CME.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Interfaces
{
    public interface IAdminService
    {
        Task<AdminDashboardSummaryDto> GetDashboardSummaryAsync();
        Task<IEnumerable<User>> GetPendingUsersAsync();
        Task<IEnumerable<User>> GetUsersByRoleAsync(string role);
        Task<bool> ActivateUserAsync(string userId, string adminEmail);
        Task<bool> DeactivateUserAsync(string userId, string adminEmail);
        Task<bool> UpdateUserRoleAsync(string userId, string newRole, string adminEmail);
        Task<IEnumerable<CMEModel>> GetAllCMEsForAdminAsync();
        Task<bool> ToggleCMEStatusAsync(string cmeId, bool isActive, string adminEmail);
        Task<IEnumerable<CMERegistrationByUser>> GetAllRegistrationsAsync();
    }
}
