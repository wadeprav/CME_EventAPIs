using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace CME.Model
{
    public class CMEModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string CMEId { get; set; }
        public string CMEName { get; set; }
        public string CMECity { get; set; }
        public string StartDate { get; set; }
        public string StartTime { get; set; }
        public string Organizer { get; set; }
        public int CMEPoints { get; set; }
        public decimal CMEFees { get; set; }
        public string AboutCME { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public string Location { get; set; }
        public List<ScheduleItem> Schedule { get; set; }
        public string Image { get; set; }
        public string BankDetails { get; set; }

        // List of registrations for this CME event
        public List<RegistrationInfo> Registrations { get; set; }
    }

    public class ScheduleItem
    {
        public string EventDate { get; set; }
        public string EventDescription { get; set; }
    }

}
