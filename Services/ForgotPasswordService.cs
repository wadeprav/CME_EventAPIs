using CME.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace CME.Services
{
    public class ForgotPasswordService
    {
        private readonly IMongoCollection<User> _users;
        private readonly ILogger<ForgotPasswordService> _logger;

        public ForgotPasswordService(
            IMongoClient client,
            IConfiguration configuration,
            ILogger<ForgotPasswordService> logger = null)
        {
            var databaseName = configuration.GetValue<string>("MongoDb:DatabaseName");
            var database = client.GetDatabase(databaseName);
            _users = database.GetCollection<User>("users");
            _logger = logger;
        }

        public async Task<string> GenerateResetToken(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                _logger?.LogWarning("[FORGOT PASSWORD SERVICE] GenerateResetToken failed: Email parameter is null or empty.");
                return string.Empty;
            }

            email = email.ToLower().Trim();
            _logger?.LogInformation($"[FORGOT PASSWORD SERVICE] Generating reset token for Email: '{email}'.");

            string resetToken = Guid.NewGuid().ToString();

            var filter = Builders<User>.Filter.Eq(u => u.Email, email);
            var update = Builders<User>.Update.Set(u => u.ResetPasswordToken, resetToken);
            var result = await _users.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
            {
                _logger?.LogWarning($"[FORGOT PASSWORD SERVICE] GenerateResetToken: User matching email '{email}' not found in database.");
            }
            else
            {
                _logger?.LogInformation($"[FORGOT PASSWORD SERVICE] Reset token '{resetToken}' saved successfully for Email: '{email}'.");
            }

            return resetToken;
        }

        public async Task<bool> ResetPassword(string email, string resetToken, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(resetToken))
            {
                _logger?.LogWarning("[FORGOT PASSWORD SERVICE] ResetPassword failed: Email or resetToken is null or empty.");
                return false;
            }

            email = email.ToLower().Trim();
            _logger?.LogInformation($"[FORGOT PASSWORD SERVICE] Attempting password reset for Email: '{email}', Token: '{resetToken}'.");

            var filter = Builders<User>.Filter.And(
                Builders<User>.Filter.Eq(u => u.Email, email),
                Builders<User>.Filter.Eq(u => u.ResetPasswordToken, resetToken)
            );

            var user = await _users.Find(filter).FirstOrDefaultAsync();

            if (user != null)
            {
                var update = Builders<User>.Update
                    .Set(u => u.Password, newPassword)
                    .Unset(u => u.ResetPasswordToken);

                await _users.UpdateOneAsync(filter, update);
                _logger?.LogInformation($"[FORGOT PASSWORD SERVICE] Password successfully updated in database for Email: '{email}'. Reset token cleared.");
                return true;
            }

            _logger?.LogWarning($"[FORGOT PASSWORD SERVICE] ResetPassword failed for Email: '{email}'. Token mismatch or user not found.");
            return false;
        }
    }
}
