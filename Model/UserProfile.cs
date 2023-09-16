namespace CME.Model
{
    public class UserProfile
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Specialization { get; set; }
        public string EmailId { get; set; }
        public string Mobile { get; set; }
        public string UserRole { get; set; }

        // Additional properties related to the user's profile
        public string Address { get; set; }
        public string Bio { get; set; }
        public string ProfilePictureUrl { get; set; }
        // Add any other profile-related properties here
    }
}
