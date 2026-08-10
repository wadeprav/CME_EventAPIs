using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CME.Model
{
    // 🔥 Important for backward compatibility
    [BsonIgnoreExtraElements]
    public class CMERegistrationByUser
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [Required(ErrorMessage = "CME Id is required")]
        [BsonElement("CMEId")]
        public string CMEId { get; set; }

        [Required(ErrorMessage = "Email Id is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [BsonElement("emailId")]
        public string EmailId { get; set; }

        [Required(ErrorMessage = "Payment details are required")]
        [BsonElement("paymentDetails")]
        public List<CMERegistrationPaymentDetails> PaymentDetails { get; set; }

        // 🔹 Attendance
        [BsonElement("isCMEAttended")]
        [DefaultValue(false)]
        public bool IsCMEAttended { get; set; } = false;

        // 🔹 Certificate
        [BsonElement("certificateDetails")]
        public List<CMECertificateDetails> CMECertificateDetails { get; set; }

        // 🔹 Audit fields
        [BsonElement("createdBy")]
        public string CreatedBy { get; set; }

        [BsonElement("createdOn")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedBy")]
        public string UpdatedBy { get; set; }

        [BsonElement("updatedOn")]
        public DateTime? UpdatedOn { get; set; }

        // 🔹 User details (Full Name, Phone Number, Specialization, etc.)
        [BsonElement("userDetails")]
        [JsonPropertyName("userDetails")]
        public RegistrationUserDetails UserDetails { get; set; }

        [BsonElement("fullName")]
        [JsonPropertyName("fullName")]
        public string FullName { get; set; }

        [BsonElement("phoneNumber")]
        [JsonPropertyName("phoneNumber")]
        public string PhoneNumber { get; set; }
    }

    // ======================================================
    // REGISTRATION USER DETAILS
    // ======================================================
    [BsonIgnoreExtraElements]
    public class RegistrationUserDetails
    {
        [BsonElement("fullName")]
        [JsonPropertyName("fullName")]
        public string FullName { get; set; } = string.Empty;

        [BsonElement("phoneNumber")]
        [JsonPropertyName("phoneNumber")]
        public string PhoneNumber { get; set; } = string.Empty;

        [BsonElement("mobile")]
        [JsonPropertyName("mobile")]
        public string Mobile { get; set; } = string.Empty;

        [BsonElement("prefix")]
        [JsonPropertyName("prefix")]
        public string Prefix { get; set; } = string.Empty;

        [BsonElement("firstName")]
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; } = string.Empty;

        [BsonElement("lastName")]
        [JsonPropertyName("lastName")]
        public string LastName { get; set; } = string.Empty;

        [BsonElement("email")]
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [BsonElement("specialization")]
        [JsonPropertyName("specialization")]
        public string Specialization { get; set; } = string.Empty;

        [BsonElement("hospitalOrClinic")]
        [JsonPropertyName("hospitalOrClinic")]
        public string HospitalOrClinic { get; set; } = string.Empty;

        [BsonElement("licenseNumber")]
        [JsonPropertyName("licenseNumber")]
        public string LicenseNumber { get; set; } = string.Empty;

        [BsonElement("userRole")]
        [JsonPropertyName("userRole")]
        public string UserRole { get; set; } = string.Empty;

        [BsonElement("city")]
        [JsonPropertyName("city")]
        public string City { get; set; } = string.Empty;

        [BsonElement("state")]
        [JsonPropertyName("state")]
        public string State { get; set; } = string.Empty;
    }

    // ======================================================
    // CERTIFICATE DETAILS
    // ======================================================
    [BsonIgnoreExtraElements]
    public class CMECertificateDetails
    {
        //[Required(ErrorMessage = "Certificate number is required")]
        [BsonElement("certificateNumber")]
        public string CertificateNumber { get; set; }

        //[Required(ErrorMessage = "Certificate name is required")]
        [BsonElement("certificateName")]
        public string CertificateName { get; set; }

        //[Required(ErrorMessage = "Issue date is required")]
        [BsonElement("issuedDate")]
        public DateTime IssuedDate { get; set; }

        [BsonElement("validTill")]
        public DateTime? ValidTill { get; set; }

        [BsonElement("creditPoints")]
        public int CreditPoints { get; set; }

        [BsonElement("certificateUrl")]
        public string CertificateUrl { get; set; }

        [BsonElement("issuedBy")]
        public string IssuedBy { get; set; }

        [BsonElement("attachments")]
        public List<CMECertificateAttachment> Attachments { get; set; }
    }

    // ======================================================
    // PAYMENT DETAILS
    // ======================================================
    [BsonIgnoreExtraElements]
    public class CMERegistrationPaymentDetails
    {
        [Range(0, double.MaxValue, ErrorMessage = "Amount must be greater than or equal to 0")]
        [BsonElement("amount")]
        public decimal Amount { get; set; }

        //[Required(ErrorMessage = "Payment date is required")]
        [BsonElement("date")]
        public DateTime Date { get; set; }

        //[Required(ErrorMessage = "Payment status is required")]
        [BsonElement("status")]
        [BsonRepresentation(BsonType.String)]
        public PaymentStatus Status { get; set; }

        //[Required(ErrorMessage = "Mode of payment is required")]
        [BsonElement("modeOfPayment")]
        public string ModeOfPayment { get; set; }

        [BsonElement("transactionId")]
        public string TransactionId { get; set; }
    }

    // ======================================================
    // PAYMENT STATUS ENUM
    // ======================================================
    public enum PaymentStatus
    {
        Pending,
        Confirmed,
        Rejected,
        Reversal
    }

    // ======================================================
    // UPDATE DTO (API ONLY)
    // ======================================================
    [BsonIgnoreExtraElements]
    public class UpdateCMEStatusDto
    {
        [Required]
        public string CMEId { get; set; }

        [Required, EmailAddress]
        public string EmailId { get; set; }

        public PaymentStatus? PaymentStatus { get; set; }

        // 🔥 Support "status": "Confirmed" field alias sent by frontend/clients
        public string Status { get; set; }

        public string ModeOfPayment { get; set; }

        public string TransactionId { get; set; }

        public bool? IsCMEAttended { get; set; }

        public string UpdatedBy { get; set; }   // admin / system / email
        public string UpdatedOn { get; set; }   // admin / system / email
    }

    [BsonIgnoreExtraElements]
    public class CMECertificateAttachment
    {
        [BsonElement("fileName")]
        public string FileName { get; set; }

        [BsonElement("fileUrl")]
        public string FileUrl { get; set; }

        [BsonElement("fileType")]
        public string FileType { get; set; }

        [BsonElement("fileSize")]
        public long FileSize { get; set; }

        [BsonElement("uploadedOn")]
        public DateTime UploadedOn { get; set; } = DateTime.UtcNow;
    }
}
