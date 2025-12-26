using CME.Interface;
using CME.Model;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System;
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

        public async Task<ActionResult<User>> GetByEmailId(string EmailId)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Email, EmailId);
            return await _users.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<User> GetByUsername(string username)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Email, username);
            return await _users.Find(filter).FirstOrDefaultAsync();
        }
        public async Task<User> CheckLogin(UserLoginDto userLoginDto)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Email, userLoginDto.Email);
            var user = await _users.Find(filter).FirstOrDefaultAsync();

            // Check if the provided password matches the user's password
            if (user != null && user.Password == userLoginDto.Password)
            {
                return user;
            }
            return null;
        }

        public async Task Create(User user)
        {
            await _users.InsertOneAsync(user);
        }

        public async Task Update(User user)
        {
            try
            {
                var filter = Builders<User>.Filter.Eq(u => u.Id, user.Id);
                await _users.ReplaceOneAsync(filter, user);
            }
            catch (Exception ex)
            {
                // Log exception here (ILogger recommended)
                throw new Exception("Error occurred while updating the user.", ex);
            }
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
                    Username = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Specialization = user.Specialization,
                    EmailId = user.Email,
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