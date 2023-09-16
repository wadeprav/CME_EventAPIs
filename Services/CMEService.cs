using CME.Interface;
using CME.Interfaces;
using CME.Model;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Services
{
    public class CMEService : ICMEService
    {
        private readonly IMongoCollection<CMEModel> _cmes;

        public CMEService(IMongoClient client, string databaseName)
        {
            var database = client.GetDatabase(databaseName);
            _cmes = database.GetCollection<CMEModel>("cmes");
        }

        public bool AddCME(CMEModel cmeEvent)
        {
            try
            {
                _cmes.InsertOne(cmeEvent);
                return true; // Insertion was attempted without exceptions
            }
            catch (Exception ex)
            {
                // Handle any exceptions that might occur during insertion
                // For example, you could log the exception details
                return false; // Insertion failed
            }
        }

        public bool DeleteCME(string id)
        {
            var filter = Builders<CMEModel>.Filter.Eq(c => c.CMEId, id);
            var deleteResult = _cmes.DeleteOne(filter);

            // Check if the delete was successful (DeletedCount > 0)
            return deleteResult.DeletedCount > 0;
        }

        public IEnumerable<CMEModel> GetAllCME(string location)
        {
            var filter = Builders<CMEModel>.Filter.Empty;

            if (!string.IsNullOrEmpty(location))
            {
                filter = Builders<CMEModel>.Filter.Eq(c => c.Location, location);
            }

            return _cmes.Find(filter).ToList();
        }

        public CMEModel GetCMEByCmeId(string cmeId)
        {
            var filter = Builders<CMEModel>.Filter.Eq(c => c.CMEId, cmeId);
            return _cmes.Find(filter).FirstOrDefault();
        }

        public bool UpdateCME(string id, CMEModel cmeEvent)
        {
            var filter = Builders<CMEModel>.Filter.Eq(c => c.CMEId, id);
            var update = Builders<CMEModel>.Update
                .Set(c => c.CMEName, cmeEvent.CMEName)
                .Set(c => c.CMECity, cmeEvent.CMECity)
                .Set(c => c.StartDate, cmeEvent.StartDate)
                .Set(c => c.StartTime, cmeEvent.StartTime)
                .Set(c => c.Organizer, cmeEvent.Organizer)
                .Set(c => c.CMEPoints, cmeEvent.CMEPoints)
                .Set(c => c.CMEFees, cmeEvent.CMEFees)
                .Set(c => c.AboutCME, cmeEvent.AboutCME)
                .Set(c => c.ContactName, cmeEvent.ContactName)
                .Set(c => c.ContactPhone, cmeEvent.ContactPhone)
                .Set(c => c.ContactEmail, cmeEvent.ContactEmail)
                .Set(c => c.Location, cmeEvent.Location)
                .Set(c => c.Schedule, cmeEvent.Schedule)
                .Set(c => c.Image, cmeEvent.Image)
                .Set(c => c.BankDetails, cmeEvent.BankDetails);

            var updateResult = _cmes.UpdateOne(filter, update);

            // Check if the update was successful (ModifiedCount > 0)
            return updateResult.ModifiedCount > 0;
        }
    }
}
