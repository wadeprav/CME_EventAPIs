namespace CME.Model
{
    public class RegistrationInfo
    {
        public string EmailId { get; set; } // Unique identifier for the user registering for the CME event
        public string RegistrationDate { get; set; } // Date and time when the registration was made
        public decimal RegistrationFee { get; set; } // Fee paid for registration
        public string PaymentTransactionId { get; set; } // Unique identifier for the payment transaction
        // Add other registration-related properties as needed

        // You can also include validation logic or methods here
    }
}
