using CME.Interface;
using CME.Model;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace CME.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IMongoCollection<User> _users;

        public UserProfileService(IMongoClient client, string databaseName)
        {
            var database = client.GetDatabase(databaseName);
            _users = database.GetCollection<User>("users");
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
                    Address = "",
                    Bio = "",
                    ProfilePictureUrl = ""
                // Add other profile properties as needed
            };

            return userProfile;
        }

            return null; // User not found
        }

    public async Task<bool> UpdateUserProfile(string id, UserProfile updatedProfile)
    {
        var filter = Builders<User>.Filter.Eq(u => u.Id, id);
        var user = await _users.Find(filter).FirstOrDefaultAsync();

        if (user != null)
        {
            // Update the user's profile properties with the updatedProfile object
            user.FirstName = updatedProfile.FirstName;
            user.LastName = updatedProfile.LastName;
            user.Specialization = updatedProfile.Specialization;
            user.EmailId = updatedProfile.EmailId;
            user.Mobile = updatedProfile.Mobile;
            user.UserRole = updatedProfile.UserRole;

            // You can add more profile properties here

            // Update the user's document in the database
            var updateResult = await _users.ReplaceOneAsync(filter, user);

            // Check if the update was successful
            return updateResult.IsAcknowledged && updateResult.ModifiedCount > 0;
        }

        return false; // User not found
    }
}
}
