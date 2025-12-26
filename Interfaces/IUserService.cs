using CME.Model;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Interface
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAll();
        Task<User> GetById(string id);
        Task<ActionResult<User>> GetByEmailId(string EmailId);
        Task<User> CheckLogin(UserLoginDto userLoginDto);
        Task<User> GetByUsername(string username);
        Task Create(User user);
        Task Update(User user);
        Task Delete(string id);
    }
    public interface IUserProfileService
    {
        Task<UserProfile> GetUserProfileById(string id);
        Task<bool> UpdateUserProfile(string id, UserProfile updatedProfile);
    }
}
