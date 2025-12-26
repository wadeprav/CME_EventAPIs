using CME.Interfaces;
using CME.Model;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Services
{
    public class CMERegistrationService : ICMERegistrationService
    {
        private readonly IMongoCollection<CMERegistrationByUser> _registrations;
        private readonly IMongoCollection<CMEModel> _cmes;

        public CMERegistrationService(IMongoClient client, string databaseName)
        {
            var db = client.GetDatabase(databaseName);

            _registrations = db.GetCollection<CMERegistrationByUser>("cme_registration");
            _cmes = db.GetCollection<CMEModel>("cmes");
        }

        // 🚨 SINGLE place where seats are incremented
        public async Task<bool> RegisterUserForCME(CMERegistrationByUser registrationInfo)
        {
            // 1️⃣ Prevent duplicate registration
            var exists = await _registrations.Find(x =>
                x.CMEId == registrationInfo.CMEId &&
                x.EmailId == registrationInfo.EmailId
            ).AnyAsync();

            if (exists)
                throw new Exception("User already registered for this CME.");

            // 2️⃣ Increment seat FIRST (atomic)
            var seatUpdated = await IncrementRegisteredSeatsAsync(registrationInfo.CMEId);
            if (!seatUpdated)
                return false; // CME full

            try
            {
                // 3️⃣ Insert registration
                await _registrations.InsertOneAsync(registrationInfo);
                return true;
            }
            catch
            {
                // 4️⃣ Rollback seat increment if insert fails
                await RollbackSeatIncrement(registrationInfo.CMEId);
                throw;
            }
        }

        public async Task<List<CMERegistrationByUser>> GetCMERegistrationsByUser(string? emailId)
        {
            var filter = string.IsNullOrEmpty(emailId)
                ? Builders<CMERegistrationByUser>.Filter.Empty
                : Builders<CMERegistrationByUser>.Filter.Eq(x => x.EmailId, emailId);

            return await _registrations.Find(filter).ToListAsync();
        }

        // ✅ Atomic +1 (constructor NOT involved)
        private async Task<bool> IncrementRegisteredSeatsAsync(string cmeId)
        {
            var filter = Builders<CMEModel>.Filter.And(
                Builders<CMEModel>.Filter.Eq(x => x.CMEId, cmeId),
                Builders<CMEModel>.Filter.Where(x => x.RegisteredSeats < x.TotalSeats)
            );

            var update = Builders<CMEModel>.Update.Inc(x => x.RegisteredSeats, 1);

            var result = await _cmes.UpdateOneAsync(filter, update);
            return result.ModifiedCount == 1;
        }

        // 🔁 Rollback (-1)
        private async Task RollbackSeatIncrement(string cmeId)
        {
            var filter = Builders<CMEModel>.Filter.Eq(x => x.CMEId, cmeId);
            var update = Builders<CMEModel>.Update.Inc(x => x.RegisteredSeats, -1);

            await _cmes.UpdateOneAsync(filter, update);
        }
    }
}
