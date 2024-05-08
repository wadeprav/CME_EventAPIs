using CME.Model;
using System.Threading.Tasks;

namespace CME.Interfaces
{
    public interface ICMERegistrationService
    {
        Task<bool> RegisterUserForCME(RegistrationInfo registrationInfo);
    }
}
