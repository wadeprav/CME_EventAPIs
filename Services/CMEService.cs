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
                Console.WriteLine($"Error during CME insertion: {ex.Message}");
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
        public bool UpdateCME(string cmeId, CMEUpdateDTO cmeUpdate)
        {
            var filter = Builders<CMEModel>.Filter.Eq(c => c.CMEId, cmeId);
            var update = Builders<CMEModel>.Update
                .Set(c => c.CMEName, cmeUpdate.CMEName)
                .Set(c => c.CMECity, cmeUpdate.CMECity)
                .Set(c => c.StartDate, cmeUpdate.StartDate)
                .Set(c => c.StartTime, cmeUpdate.StartTime)
                .Set(c => c.CMEPoints, cmeUpdate.CMEPoints)
                .Set(c => c.CMEFees, cmeUpdate.CMEFees)
                .Set(c => c.AboutCME, cmeUpdate.AboutCME)
                .Set(c => c.Location, cmeUpdate.Location);

            var updateResult = _cmes.UpdateOne(filter, update);

            return updateResult.ModifiedCount > 0;
        }
    }
}
