using CME.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Interfaces
{
    public interface ICMERegistrationService
    {
        Task<bool> RegisterUserForCME(CMERegistrationByUser registrationInfo);
        Task<List<CMERegistrationByUser>> GetCMERegistrationByUserByCME(string? emailId = null, string? cmeId = null);
        Task<bool> UpdateStatusAndAttendance(UpdateCMEStatusDto dto);
    }
}
