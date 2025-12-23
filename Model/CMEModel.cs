using CME.Model;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace CME.Model
{
    public class CMEModel
    {
        // ===== Mongo Id =====
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        // ===== BASIC DETAILS =====
        public string CMEId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        // ===== SPECIALITY & CATEGORY =====
        public List<string> Speciality { get; set; }
        public List<string> CMECategories { get; set; }

        // ===== DATE & TIME =====
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }

        // ===== LOCATION =====
        public Location Location { get; set; }

        // ===== REGISTRATION & FEES =====
        public List<RegistrationFee> RegistrationFees { get; set; }
        public int Credits { get; set; }
        public int TotalSeats { get; set; }
        public int RegisteredSeats { get; set; }

        // UI specific (per user)
        public bool IsRegistered { get; set; }

        // ===== SCHEDULE =====
        public List<Schedule> Schedule { get; set; }

        // ===== SPEAKERS =====
        public List<Speaker> Speakers { get; set; }

        // ===== ORGANIZER =====
        public Organizer Organizer { get; set; }

        // ===== CONTACT =====
        public Contact Contact { get; set; }

        // ===== PAYMENT DETAILS =====
        public PaymentDetails PaymentDetails { get; set; }

        // ===== ADDITIONAL INFORMATION =====
        public List<string> AdditionalInformation { get; set; }
    }

    // ========================= SUPPORTING MODELS =========================

    public class Location
    {
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
    }

    public class RegistrationFee
    {
        public string Category { get; set; }       // Student / Doctor / Delegate
        public decimal Price { get; set; }
        public string Rule { get; set; }           // Early Bird / Regular
        public decimal DiscountPercent { get; set; }
    }

    public class Schedule
    {
        public DateTime Date { get; set; }
        public string Time { get; set; }
        public string Topics { get; set; }
    }

    public class Speaker
    {
        public string Name { get; set; }
        public string Speciality { get; set; }
        public string Designation { get; set; }
        public bool IsKeySpeaker { get; set; }
        public string Details { get; set; }
        public string ProfileImage { get; set; }
    }

    public class Organizer
    {
        public string Organization { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Website { get; set; }
        public string Committee { get; set; } // Optional
    }

    public class Contact
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }

    public class PaymentDetails
    {
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public string IFSCCode { get; set; }
        public string UPICode { get; set; }
        public DateTime Date { get; set; }
    }
}

public class CMEUpdateDTO
{
    public string Title { get; set; }
    public string Description { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }

    public int Credits { get; set; }
    public int TotalSeats { get; set; }

    public Location Location { get; set; }
    public List<RegistrationFee> RegistrationFees { get; set; }
    public List<string> CMECategories { get; set; }
    public List<string> Speciality { get; set; }

    public List<string> AdditionalInformation { get; set; }
    public List<Schedule> Schedule { get; set; }
    public List<Speaker> Speakers { get; set; }

    public Organizer Organizer { get; set; }
    public Contact Contact { get; set; }
    public PaymentDetails PaymentDetails { get; set; }
}


//using MongoDB.Bson;
//using MongoDB.Bson.Serialization.Attributes;
//using System;
//using System.Collections.Generic;

//namespace CME.Model
//{
//    public class CMEModel
//    {
//        [BsonId]
//        [BsonRepresentation(BsonType.ObjectId)]
//        public string Id { get; set; }
//        public string CMEId { get; set; }
//        public string CMEName { get; set; }
//        public string CMECity { get; set; }
//        public DateTime StartDate { get; set; } = DateTime.MinValue;
//        public TimeSpan StartTime { get; set; } = TimeSpan.MinValue;
//        public int? OrganizerId { get; set; }
//        public int? CMEPoints { get; set; }
//        public decimal CMEFees { get; set; }
//        public string AboutCME { get; set; }
//        public string Location { get; set; }
//        public string Image { get; set; }
//        public int? BankDetailsId { get; set; }
//        public Organizer Organizer { get; set; }
//        public BankAccount BankAccount { get; set; }
//        public List<Scheduler> Schedules { get; set; }
//    }

//    public class Organizer
//    {
//        public string ContactSalutation { get; set; }
//        public string ContactName { get; set; }
//        public string ContactPhone { get; set; }
//        public string ContactEmail { get; set; }
//        public string OrganizationName { get; set; }
//    }

//    // Bank Account Model
//    public class BankAccount
//    {
//        public string AccountName { get; set; }
//        public string AccountNumber { get; set; }
//        public string BankName { get; set; }
//        public string IFSCCode { get; set; }
//    }

//    // Scheduler Model
//    public class Scheduler
//    {
//        public string SpeakerCodeNumber { get; set; }
//        public string SpeakerTopic { get; set; }
//        public string SpeakerTopicDescription { get; set; }
//        public string SpeakerName { get; set; }
//        public DateTime StartDate { get; set; } = DateTime.MinValue;
//        public DateTime EndDate { get; set; } = DateTime.MinValue;
//        public TimeSpan StartTime { get; set; } = TimeSpan.MinValue;
//        public TimeSpan EndTime { get; set; } = TimeSpan.MinValue;

//    }

//    public class CMEUpdateDTO
//    {
//        public string CMEName { get; set; }
//        public string CMECity { get; set; }
//        public DateTime? StartDate { get; set; } = DateTime.MinValue;
//        public TimeSpan? StartTime { get; set; } = TimeSpan.MinValue;
//        public int? CMEPoints { get; set; }
//        public decimal? CMEFees { get; set; }
//        public string AboutCME { get; set; }
//        public string Location { get; set; }
//    }
//}
