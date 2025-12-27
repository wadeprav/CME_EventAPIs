using CME.Interfaces;
using CME.Model;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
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

        // ======================================================
        // REGISTER USER FOR CME (ATOMIC + SAFE)
        // ======================================================
        public async Task<bool> RegisterUserForCME(CMERegistrationByUser registration)
        {
            if (registration == null)
                throw new ArgumentNullException(nameof(registration));

            if (string.IsNullOrEmpty(registration.CMEId) ||
                string.IsNullOrEmpty(registration.EmailId))
                throw new ArgumentException("CMEId and EmailId are required.");

            registration.EmailId = registration.EmailId.ToLower();

            var alreadyRegistered = await _registrations.Find(x =>
                x.CMEId == registration.CMEId &&
                x.EmailId == registration.EmailId
            ).AnyAsync();

            if (alreadyRegistered)
                throw new InvalidOperationException("User already registered for this CME.");

            var seatReserved = await IncrementRegisteredSeatsAsync(registration.CMEId);
            if (!seatReserved)
                throw new InvalidOperationException("CME is full.");

            try
            {
                if (registration.PaymentDetails == null)
                    registration.PaymentDetails = new List<CMERegistrationPaymentDetails>();

                if (registration.CMECertificateDetails == null)
                    registration.CMECertificateDetails = new List<CMECertificateDetails>();

                registration.IsCMEAttended = false;

                await _registrations.InsertOneAsync(registration);
                return true;
            }
            catch (MongoWriteException ex)
            {
                await RollbackSeatIncrement(registration.CMEId);
                throw new Exception("Failed to register user for CME.", ex);
            }
        }

        // ======================================================
        // GET REGISTRATIONS (BY EMAIL / CME)
        // ======================================================
        public async Task<List<CMERegistrationByUser>> GetCMERegistrationByUserByCME(
            string? emailId,
            string? cmeId)
        {
            if (string.IsNullOrEmpty(emailId) && string.IsNullOrEmpty(cmeId))
                throw new ArgumentException("Either EmailId or CMEId must be provided.");

            var filters = new List<FilterDefinition<CMERegistrationByUser>>();

            if (!string.IsNullOrEmpty(emailId))
                filters.Add(Builders<CMERegistrationByUser>.Filter.Eq(
                    x => x.EmailId, emailId.ToLower()));

            if (!string.IsNullOrEmpty(cmeId))
                filters.Add(Builders<CMERegistrationByUser>.Filter.Eq(
                    x => x.CMEId, cmeId));

            var finalFilter = Builders<CMERegistrationByUser>.Filter.And(filters);

            return await _registrations.Find(finalFilter).ToListAsync();
        }

        // ======================================================
        // ATOMIC +1 SEAT RESERVATION
        // ======================================================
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

        // ======================================================
        // ROLLBACK (-1 SEAT)
        // ======================================================
        private async Task RollbackSeatIncrement(string cmeId)
        {
            var filter = Builders<CMEModel>.Filter.Eq(x => x.CMEId, cmeId);
            var update = Builders<CMEModel>.Update.Inc(x => x.RegisteredSeats, -1);

            await _cmes.UpdateOneAsync(filter, update);
        }
    }
}
