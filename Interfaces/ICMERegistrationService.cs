using CME.Model;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Interfaces
{
    public interface ICMERegistrationService
    {
        Task<bool> RegisterUserForCME(CMERegistrationByUser registrationInfo);
        Task<List<CMERegistrationByUser>> GetCMERegistrationByUserByCME(string? emailId = null, string? cmeId = null);
        Task<CMERegistrationByUser> UpdateStatusAndAttendance(UpdateCMEStatusDto dto);

        Task<bool> AddCertificateAttachmentsAsync(
        string cmeId,
        string emailId,
        string certificateNumber,
        IFormFileCollection files);

        Task<bool> DeleteCertificateAttachmentAsync(
            string cmeId,
            string emailId,
            string certificateNumber,
            string fileName);
    }
}
