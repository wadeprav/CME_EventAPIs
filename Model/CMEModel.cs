using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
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
        public DateTime StartDate { get; set; } = DateTime.MinValue;
        public TimeSpan StartTime { get; set; } = TimeSpan.MinValue;
        public int? OrganizerId { get; set; }
        public int? CMEPoints { get; set; }
        public decimal CMEFees { get; set; }
        public string AboutCME { get; set; }
        public string Location { get; set; }
        public string Image { get; set; }
        public int? BankDetailsId { get; set; }
        public Organizer Organizer { get; set; }
        public BankAccount BankAccount { get; set; }
        public List<Scheduler> Schedules { get; set; }
    }

    public class Organizer
    {
        public string ContactSalutation { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public string OrganizationName { get; set; }
    }

    // Bank Account Model
    public class BankAccount
    {
        public string AccountName { get; set; }
        public string AccountNumber { get; set; }
        public string BankName { get; set; }
        public string IFSCCode { get; set; }
    }

    // Scheduler Model
    public class Scheduler
    {
        public string SpeakerCodeNumber { get; set; }
        public string SpeakerTopic { get; set; }
        public string SpeakerTopicDescription { get; set; }
        public string SpeakerName { get; set; }
        public DateTime StartDate { get; set; } = DateTime.MinValue;
        public DateTime EndDate { get; set; } = DateTime.MinValue;
        public TimeSpan StartTime { get; set; } = TimeSpan.MinValue;
        public TimeSpan EndTime { get; set; } = TimeSpan.MinValue;

    }

    public class CMEUpdateDTO
    {
        public string CMEName { get; set; }
        public string CMECity { get; set; }
        public DateTime? StartDate { get; set; } = DateTime.MinValue;
        public TimeSpan? StartTime { get; set; } = TimeSpan.MinValue;
        public int? CMEPoints { get; set; }
        public decimal? CMEFees { get; set; }
        public string AboutCME { get; set; }
        public string Location { get; set; }
    }
}
