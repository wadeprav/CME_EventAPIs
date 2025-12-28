using CME.Model;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAll();
        Task<User> GetUser(string? id = null, string? email = null);
        Task<User> CheckLogin(UserLoginDto userLoginDto);
        Task Create(User user);
        Task Update(User user);
        Task Delete(string id);
    }
}
