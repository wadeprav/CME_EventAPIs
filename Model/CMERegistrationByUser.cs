using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.ComponentModel.DataAnnotations;

namespace CME.Model
{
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
        public CMERegistrationPaymentDetails PaymentDetails { get; set; }
        [BsonElement("createdBy")]
        public string CreatedBy{ get; set; }
    }

    public class CMERegistrationPaymentDetails
    {
        [Range(0, double.MaxValue, ErrorMessage = "Amount must be greater than or equal to 0")]
        [BsonElement("amount")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Payment date is required")]
        [BsonElement("date")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Payment status is required")]
        [BsonElement("status")]
        [BsonRepresentation(BsonType.String)] // ✅ MongoDB enum as string
        public PaymentStatus Status { get; set; }

        [Required(ErrorMessage = "Mode of payment is required")]
        [BsonElement("modeOfPayment")]
        public string ModeOfPayment { get; set; }

        [BsonElement("transactionId")]
        public string TransactionId { get; set; }
    }

    public enum PaymentStatus
    {
        Pending,
        Confirmed,
        Rejected
    }
}
