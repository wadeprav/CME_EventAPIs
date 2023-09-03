using CME.Model;
using System.Collections.Generic;
using System.Linq;

namespace CME.Services
{
    public class UserRepository
    {
        private List<User> _users = new List<User>();

        public void RegisterUser(User user)
        {
            _users.Add(user);
        }

        public User GetUserById(string userId)
        {
            return _users.FirstOrDefault(u => u.UserId == userId);
        }
    }
}
