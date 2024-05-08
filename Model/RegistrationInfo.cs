using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CME.Model
{
    public class RegistrationInfo
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string CMEId { get; set; }
        public string EmailId { get; set; } // Unique identifier for the user registering for the CME event
        public string RegistrationDate { get; set; } // Date and time when the registration was made
        public decimal RegistrationFee { get; set; } // Fee paid for registration
        public string PaymentTransactionId { get; set; } // Unique identifier for the payment transaction
    }
}
