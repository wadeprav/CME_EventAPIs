using CME.Model;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;

namespace CME.Services
{
    public class ForgotPasswordService
    {
        private readonly IMongoCollection<User> _users;

        public ForgotPasswordService(IMongoClient client, IConfiguration configuration)
        {
            var databaseName = configuration.GetValue<string>("MongoDb:DatabaseName");
            var database = client.GetDatabase(databaseName);
            _users = database.GetCollection<User>("users");
        }

        public async Task<string> GenerateResetToken(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return string.Empty;

            email = email.ToLower().Trim();

            // Generate a random reset token (you can use a library like Guid)
            string resetToken = Guid.NewGuid().ToString();

            // Store the reset token in the user's document
            var filter = Builders<User>.Filter.Eq(u => u.Email, email);
            var update = Builders<User>.Update.Set(u => u.ResetPasswordToken, resetToken);
            await _users.UpdateOneAsync(filter, update);

            return resetToken;
        }

        public async Task<bool> ResetPassword(string email, string resetToken, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(resetToken))
                return false;

            email = email.ToLower().Trim();

            // Check if the reset token matches the one stored in the user's document
            var filter = Builders<User>.Filter.And(
                Builders<User>.Filter.Eq(u => u.Email, email),
                Builders<User>.Filter.Eq(u => u.ResetPasswordToken, resetToken)
            );

            var user = await _users.Find(filter).FirstOrDefaultAsync();

            if (user != null)
            {
                // Update the user's password with the new password
                var update = Builders<User>.Update
                    .Set(u => u.Password, newPassword)
                    .Unset(u => u.ResetPasswordToken);

                await _users.UpdateOneAsync(filter, update);
                return true;
            }

            return false; // Invalid token or email
        }
        public async Task<string> GetUserIdByEmail(string email)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Email, email);
            var user = await _users.Find(filter).FirstOrDefaultAsync();

            if (user != null)
            {
                return user.Email;
            }

            return null; // User not found
        }
    }
}
