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
        private List<Speaker>? _speaker;
        private List<Speaker>? _speakers;
        private string? _topics;
        private string? _topic;
        private string? _startTime;
        private string? _endTime;
        private string? _time;

        [BsonElement("date")]
        [JsonPropertyName("date")]
        public DateTime Date { get; set; }

        [BsonElement("startTime")]
        [JsonPropertyName("startTime")]
        public string StartTime
        {
            get => _startTime ?? string.Empty;
            set
            {
                _startTime = value;
                UpdateCompositeTime();
            }
        }

        [BsonElement("endTime")]
        [JsonPropertyName("endTime")]
        public string EndTime
        {
            get => _endTime ?? string.Empty;
            set
            {
                _endTime = value;
                UpdateCompositeTime();
            }
        }

        [BsonElement("time")]
        [JsonPropertyName("time")]
        public string Time
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_time)) return _time;
                if (string.IsNullOrWhiteSpace(_startTime)) return string.Empty;
                return string.IsNullOrWhiteSpace(_endTime) ? _startTime : $"{_startTime} - {_endTime}";
            }
            set => _time = value;
        }

        [BsonElement("topics")]
        [JsonPropertyName("topics")]
        public string Topics
        {
            get => _topics ?? _topic ?? string.Empty;
            set => _topics = value;
        }

        [BsonElement("topic")]
        [JsonPropertyName("topic")]
        public string Topic
        {
            get => _topic ?? _topics ?? string.Empty;
            set => _topic = value;
        }

        // 🔥 Speakers per session (Accepts single object or array; exposes both 'speaker' and 'speakers')
        [BsonElement("speaker")]
        [JsonPropertyName("speaker")]
        [JsonConverter(typeof(SingleOrListConverter<Speaker>))]
        public List<Speaker>? Speaker
        {
            get => _speaker ?? _speakers;
            set
            {
                _speaker = value;
                if (_speakers == null && value != null) _speakers = value;
            }
        }

        [BsonElement("speakers")]
        [JsonPropertyName("speakers")]
        [JsonConverter(typeof(SingleOrListConverter<Speaker>))]
        public List<Speaker>? Speakers
        {
            get => _speakers ?? _speaker;
            set
            {
                _speakers = value;
                if (_speaker == null && value != null) _speakers = value;
            }
        }

        private void UpdateCompositeTime()
        {
            if (string.IsNullOrWhiteSpace(_time))
            {
                if (!string.IsNullOrWhiteSpace(_startTime) && !string.IsNullOrWhiteSpace(_endTime))
                {
                    _time = $"{_startTime} - {_endTime}";
                }
                else if (!string.IsNullOrWhiteSpace(_startTime))
                {
                    _time = _startTime;
                }
            }
        }
    }

    [BsonIgnoreExtraElements]
    public class Speaker
    {
        [BsonElement("prefix")]
        [JsonPropertyName("prefix")]
        public string Prefix { get; set; } = string.Empty;

        [BsonElement("name")]
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("speciality")]
        [JsonPropertyName("speciality")]
        public string Speciality { get; set; } = string.Empty;

        [BsonElement("designation")]
        [JsonPropertyName("designation")]
        public string Designation { get; set; } = string.Empty;

        [BsonElement("isKeySpeaker")]
        [JsonPropertyName("isKeySpeaker")]
        public bool IsKeySpeaker { get; set; }

        [BsonElement("details")]
        [JsonPropertyName("details")]
        public string Details { get; set; } = string.Empty;

        [BsonElement("profileImage")]
        [JsonPropertyName("profileImage")]
        public string ProfileImage { get; set; } = string.Empty;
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
