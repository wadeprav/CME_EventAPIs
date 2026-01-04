using System.Threading.Tasks;

namespace CME.Interfaces
{
    public interface IWhatsAppNotificationService
    {
        Task<string> SendMessageAsync(string mobileNumber, string message);
    }
}
