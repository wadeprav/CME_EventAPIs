using CME.Model;
using System.Threading.Tasks;

namespace CME.Interfaces
{
    public interface IJwtService
    {
        Task<string> GenerateToken(User user);
    }
}
