using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CME.Utilities;

namespace CME.Model
{
    // =====================================================
    // CME MAIN MODEL
    // =====================================================
    [BsonIgnoreExtraElements]
    public class CMEModel
    {
        public CMEModel()
        {
            CMEId = GenerateCMEId();
            IsActive = true;
            RegisteredSeats = 0;
        }

        private static string GenerateCMEId()
            => $"CME_{DateTime.UtcNow:yyyyMMddHHmmssfff}";

        // =========================
        // Mongo Identity
        // =========================
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        // =========================
        // Basic Details
        // =========================
        [Required]
        [BsonElement("CMEId")]
        public string CMEId { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        // =========================
        // Classification
        // =========================
        public List<string> Speciality { get; set; }
        public List<string> CMECategories { get; set; }

        // =========================
        // Date & Time
        // =========================
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }

        // =========================
        // Location
        // =========================
        public Location Location { get; set; }

        // =========================
        // Registration
        // =========================
        public List<RegistrationFee> RegistrationFees { get; set; }
        public int Credits { get; set; }
        public int TotalSeats { get; set; }
        public int RegisteredSeats { get; set; }

        // =========================
        // Status
        // =========================
        public bool IsActive { get; set; }

        // =========================
        // Schedule (Speakers nested)
        // =========================
        public List<Schedule> Schedule { get; set; }

        // =========================
        // Organizer & Contact
        // =========================
        public Organizer Organizer { get; set; }
        public Contact Contact { get; set; }

        // =========================
        // Payment
        // =========================
        public PaymentDetails PaymentDetails { get; set; }

        // =========================
        // Additional Info
        // =========================
        public List<string> AdditionalInformation { get; set; }
        public string CME_BannerFlyerImageURL { get; set; }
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
        public string Category { get; set; }
        public decimal Price { get; set; }
        public string Rule { get; set; }
        public decimal DiscountPercent { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class Schedule
    {
        public DateTime Date { get; set; }
        public string StartTime { get; set; }

        public string EndTime { get; set; }
        public string Topics { get; set; }

        // 🔥 Speakers per session (Accepts both single object or array)
        [JsonConverter(typeof(SingleOrListConverter<Speaker>))]
        public List<Speaker>? Speaker { get; set; }
    }

    public class Speaker
    {
        public string Prefix { get; set; }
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
        public string Committee { get; set; }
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

    // =====================================================
    // UPDATE DTO (API ONLY)
    // =====================================================
    public class CMEUpdateDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string StartTime { get; set; }
        public string EndTime { get; set; }

        public int? Credits { get; set; }
        public int? TotalSeats { get; set; }

        public Location Location { get; set; }
        public List<RegistrationFee> RegistrationFees { get; set; }

        public List<string> CMECategories { get; set; }
        public List<string> Speciality { get; set; }

        // 🔥 THIS REPLACES EVERYTHING
        public List<Schedule> Schedule { get; set; }

        public Organizer Organizer { get; set; }
        public Contact Contact { get; set; }

        public PaymentDetails PaymentDetails { get; set; }
        public bool? IsActive { get; set; }
    }

}
