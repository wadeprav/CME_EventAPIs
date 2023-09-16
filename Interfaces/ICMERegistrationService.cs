using CME.Model;
using System.Threading.Tasks;

namespace CME.Interfaces
{
    public interface ICMERegistrationService
    {
        Task<bool> RegisterUserForCME(string cmeId, RegistrationInfo registrationInfo);
    }
}
