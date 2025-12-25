using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;


namespace CME.Model
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Prefix { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Specialization { get; set; }
        public string Mobile { get; set; }
        public string UserRole { get; set; }
        public bool IsActive { get; set; }
        public bool Organization { get; set; }
        public string ResetPasswordToken { get; set; }
    }
    public class AuthUser
    {
        public string EmailId { get; set; }
        public string Prefix { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Specialization { get; set; }
        public string Mobile { get; set; }
        public string UserRole { get; set; }
    }
    public class AuthResponse
    {
        public AuthUser AuthUser { get; set; }
        public string Token { get; set; }
    }
    public class UserLoginDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }
}


