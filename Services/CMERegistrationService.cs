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
        private readonly IMongoCollection<CMERegistrationByUser> _cmes;

        public CMERegistrationService(IMongoClient client, string databaseName)
        {
            var database = client.GetDatabase(databaseName);
            _cmes = database.GetCollection<CMERegistrationByUser>("cme_registration");
        }

        public async Task<bool> RegisterUserForCME(CMERegistrationByUser registrationInfo)
        {
            try
            {
                _cmes.InsertOne(registrationInfo);
                return true; // Insertion was attempted without exceptions
            }
            catch (Exception ex)
            {
                throw;
            }
            return false;
        }
        public async Task<List<CMERegistrationByUser>> GetCMERegistrationsByUser(string? emailId)
        {
            var filter = string.IsNullOrEmpty(emailId)
                ? Builders<CMERegistrationByUser>.Filter.Empty
                : Builders<CMERegistrationByUser>.Filter.Eq(x => x.EmailId, emailId);

            return await _cmes.Find(filter).ToListAsync();
        }
    }
}

