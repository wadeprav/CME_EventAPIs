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
        private readonly IMongoCollection<RegistrationInfo> _cmes;

        public CMERegistrationService(IMongoClient client, string databaseName)
        {
            var database = client.GetDatabase(databaseName);
            _cmes = database.GetCollection<RegistrationInfo>("cme_registration");
        }

        public async Task<bool> RegisterUserForCME(RegistrationInfo registrationInfo)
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
    }
}

