using CME.Interface;
using CME.Model;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Services
{
    public class UserService : IUserService
    {
        private readonly IMongoCollection<User> _users;

        public UserService(IMongoClient client, string databaseName)
        {
            var database = client.GetDatabase(databaseName);
            _users = database.GetCollection<User>("users");
        }
        public async Task<IEnumerable<User>> GetAll()
        {
            var filter = Builders<User>.Filter.Empty;
            return await _users.Find(filter).ToListAsync();
        }

        public async Task<User> GetById(string id)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Id, id);
            return await _users.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<User> GetByUsername(string username)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Username, username);
            return await _users.Find(filter).FirstOrDefaultAsync();
        }

        public async Task Create(User user)
        {
            await _users.InsertOneAsync(user);
        }

        public async Task Update(User user)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Id, user.Id);
            await _users.ReplaceOneAsync(filter, user);
        }

        public async Task Delete(string id)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Id, id);
            await _users.DeleteOneAsync(filter);
        }

        public async Task<UserProfile> GetUserProfileById(string id)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Id, id);
            var user = await _users.Find(filter).FirstOrDefaultAsync();

            if (user != null)
            {
                // Create a UserProfile object with the user's profile information
                UserProfile userProfile = new UserProfile
                {
                    Id = user.Id,
                    Username = user.Username,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Specialization = user.Specialization,
                    EmailId = user.EmailId,
                    Mobile = user.Mobile,
                    UserRole = user.UserRole,
                    // Add other profile properties as needed
                };

                return userProfile;
            }

            return null; // User not found
        }
    }
}