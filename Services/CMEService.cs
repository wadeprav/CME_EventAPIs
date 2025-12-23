using CME.Interfaces;
using CME.Model;
using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CME.Services
{
    public class CMEService : ICMEService
    {
        private readonly IMongoCollection<CMEModel> _cmes;

        public CMEService(IMongoClient client, IConfiguration configuration)
        {
            var databaseName = configuration["MongoDB:DatabaseName"];
            var database = client.GetDatabase(databaseName);

            _cmes = database.GetCollection<CMEModel>("cmes");
        }

        // ================= ADD CME =================
        public bool AddCME(CMEModel cmeEvent)
        {
            if (cmeEvent == null)
                throw new ArgumentNullException(nameof(cmeEvent));

            // 🔍 Duplicate check (Business + ID)
            var isDuplicate = _cmes.Find(x =>
                x.CMEId == cmeEvent.CMEId ||
                (
                    x.Title == cmeEvent.Title &&
                    x.StartDate == cmeEvent.StartDate &&
                    x.Location.City == cmeEvent.Location.City
                )
            ).Any();

            if (isDuplicate)
                throw new Exception("A CME with the same ID or event details already exists.");

            try
            {
                _cmes.InsertOne(cmeEvent);
                return true;
            }
            catch (MongoWriteException ex)
                when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                // MongoDB unique index safety net
                throw new Exception("Duplicate CME detected. The CME ID already exists.");
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to insert CME Event.", ex);
            }
        }


        // ================= DELETE CME =================
        public bool DeleteCME(string cmeId)
        {
            var filter = Builders<CMEModel>.Filter.Eq(c => c.CMEId, cmeId);
            var result = _cmes.DeleteOne(filter);
            return result.DeletedCount > 0;
        }

        // ================= GET ALL CME =================
        public IEnumerable<CMEModel> GetAllCME(
    string speciality,
    DateTime? startDate,
    string address,
    string city,
    string state,
    string country,
    string zipCode,
    bool? isRegistered
)
        {
            var filter = Builders<CMEModel>.Filter.Empty;

            // 🔹 Speciality (array contains value)
            if (!string.IsNullOrWhiteSpace(speciality))
            {
                filter &= Builders<CMEModel>.Filter.AnyEq(
                    x => x.Speciality, speciality
                );
            }

            // 🔹 Start Date
            if (startDate.HasValue)
            {
                filter &= Builders<CMEModel>.Filter.Eq(
                    x => x.StartDate, startDate.Value.Date
                );
            }

            // 🔹 Address (partial, case-insensitive)
            if (!string.IsNullOrWhiteSpace(address))
            {
                filter &= Builders<CMEModel>.Filter.Regex(
                    x => x.Location.Address,
                    new MongoDB.Bson.BsonRegularExpression(address, "i")
                );
            }

            // 🔹 City
            if (!string.IsNullOrWhiteSpace(city))
            {
                filter &= Builders<CMEModel>.Filter.Eq(
                    x => x.Location.City, city
                );
            }

            // 🔹 State
            if (!string.IsNullOrWhiteSpace(state))
            {
                filter &= Builders<CMEModel>.Filter.Eq(
                    x => x.Location.State, state
                );
            }

            // 🔹 Country
            if (!string.IsNullOrWhiteSpace(country))
            {
                filter &= Builders<CMEModel>.Filter.Eq(
                    x => x.Location.Country, country
                );
            }

            // 🔹 Zip Code
            if (!string.IsNullOrWhiteSpace(zipCode))
            {
                filter &= Builders<CMEModel>.Filter.Eq(
                    x => x.Location.ZipCode, zipCode
                );
            }

            // 🔹 Is Registered
            if (isRegistered.HasValue)
            {
                filter &= Builders<CMEModel>.Filter.Eq(
                    x => x.IsRegistered, isRegistered.Value
                );
            }

            return _cmes.Find(filter).ToList();
        }

        // ================= GET CME BY CME ID =================
        public CMEModel GetCMEByCmeId(string cmeId)
        {
            return _cmes
                .Find(c => c.CMEId == cmeId)
                .FirstOrDefault();
        }

        // ================= UPDATE CME =================
        public bool UpdateCME(string cmeId, CMEUpdateDTO dto)
        {
            var filter = Builders<CMEModel>.Filter.Eq(c => c.CMEId, cmeId);

            var update = Builders<CMEModel>.Update
                .Set(c => c.Title, dto.Title)
                .Set(c => c.Description, dto.Description)
                .Set(c => c.StartDate, dto.StartDate)
                .Set(c => c.EndDate, dto.EndDate)
                .Set(c => c.StartTime, dto.StartTime)
                .Set(c => c.EndTime, dto.EndTime)
                .Set(c => c.Credits, dto.Credits)
                .Set(c => c.Location, dto.Location)
                .Set(c => c.RegistrationFees, dto.RegistrationFees)
                .Set(c => c.TotalSeats, dto.TotalSeats)
                .Set(c => c.CMECategories, dto.CMECategories)
                .Set(c => c.Speciality, dto.Speciality)
                .Set(c => c.AdditionalInformation, dto.AdditionalInformation)
                .Set(c => c.Schedule, dto.Schedule)
                .Set(c => c.Speakers, dto.Speakers)
                .Set(c => c.Organizer, dto.Organizer)
                .Set(c => c.Contact, dto.Contact)
                .Set(c => c.PaymentDetails, dto.PaymentDetails);

            var result = _cmes.UpdateOne(filter, update);
            return result.ModifiedCount > 0;
        }
        public bool IsDuplicateCME(CMEModel cme)
        {
            return _cmes.Find(x =>
                x.CMEId == cme.CMEId ||
                (
                    x.Title == cme.Title &&
                    x.StartDate == cme.StartDate &&
                    x.Location.City == cme.Location.City
                )
            ).Any();
        }
        public bool DeleteCME(string cmeId, out string deletedTitle)
        {
            deletedTitle = null;

            if (string.IsNullOrWhiteSpace(cmeId))
                throw new ArgumentException("CME ID is required.");

            // Find CME first (to get title for message)
            var cme = _cmes.Find(x => x.CMEId == cmeId).FirstOrDefault();

            if (cme == null)
                return false;

            deletedTitle = cme.Title;

            var deleteResult = _cmes.DeleteOne(x => x.CMEId == cmeId);
            return deleteResult.DeletedCount > 0;
        }

    }
}
