using CME.Interfaces;
using CME.Model;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Services
{
    public class CMERegistrationService : ICMERegistrationService
    {
        private readonly IMongoCollection<CMEModel> _cmes;

        public CMERegistrationService(IMongoClient client, string databaseName)
        {
            var database = client.GetDatabase(databaseName);
            _cmes = database.GetCollection<CMEModel>("cmes");
        }

        public async Task<bool> RegisterUserForCME(string cmeId, RegistrationInfo registrationInfo)
        {
            var filter = Builders<CMEModel>.Filter.Eq(c => c.CMEId, cmeId);
            var cme = await _cmes.Find(filter).FirstOrDefaultAsync();

            if (cme != null)
            {
                //// Create a new registration list if it's null
                //if (cme.Registrations == null)
                //{
                //    cme.Registrations = new List<RegistrationInfo>();
                //}

                //// Add the registrationInfo to the CME event's list of registrations
                //cme.Registrations.Add(registrationInfo);

                // Update the CME event document in the database
                var updateResult = await _cmes.ReplaceOneAsync(filter, cme);

                // Check if the update was successful
                return updateResult.IsAcknowledged && updateResult.ModifiedCount > 0;
            }

            return false; // CME event not found
        }
    }
}
