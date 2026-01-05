using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;

namespace CME.Model
{
    [BsonIgnoreExtraElements]
    public class User
    {
        // ===========================
        // MongoDB Identity
        // ===========================
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        // ===========================
        // Login / Account
        // ===========================
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; } // Store HASHED password only

        public string ResetPasswordToken { get; set; }
        public bool IsActive { get; set; } = false;

        // ===========================
        // Common User Information
        // ===========================
        public string Prefix { get; set; }          // SALUTATION: Dr / Mr / Ms
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }

        // "Doctor" | "Organizer"
        public string UserRole { get; set; }

        // true = Organizer | false = Doctor
        public bool Organization { get; set; }

        // =====================================================
        // DOCTOR PROFILE FIELDS
        // =====================================================
        public string Specialization { get; set; }
        public string HospitalOrClinic { get; set; }
        public string LicenseNumber { get; set; }
        public float Experience { get; set; } // Years

        // Education
        public string Education { get; set; }
        public string HigherEducation { get; set; }

        // =====================================================
        // PROFESSIONAL EXPERIENCE (Doctor)
        // =====================================================
        public List<ProfessionalExperience> ProfessionalExperiences { get; set; }

        // CME (Doctor)
        public int RegisteredEvents { get; set; }
        public int TotalCreditPoints { get; set; }
        public List<string> Certificates { get; set; }

        // =====================================================
        // ORGANIZER PROFILE FIELDS
        // =====================================================
        public string OrganizationName { get; set; }

        public string PrimaryPhone { get; set; }
        public string SecondaryPhone { get; set; }

        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }

        // Executive Members
        public List<ExecutiveMember> ExecutiveMembers { get; set; }

        // CME (Organizer)
        public int CreatedEvents { get; set; }

        // ===========================
        // AUDIT FIELDS
        // ===========================
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string CreatedBy { get; set; }   // UserId / Email / System

        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? UpdatedAt { get; set; }

        public string UpdatedBy { get; set; }

    }


    // ===========================
    // Organization Executive
    // ===========================
    public class ExecutiveMember
    {
        public string FullName { get; set; }
        public string Designation { get; set; }
        public string ContactNumber { get; set; }
    }

    // ===========================
    // Auth Response Models
    // ===========================
    public class AuthUser
    {
        public string Email { get; set; }
        public string Prefix { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public string UserRole { get; set; }
        public bool Organization { get; set; }
        public string Specialization { get; set; }
    }

    public class AuthResponse
    {
        public AuthUser AuthUser { get; set; }
        public string Token { get; set; }
    }

    // ===========================
    // Login DTO
    // ===========================
    public class UserLoginDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }
    public class UserSignupDto
    {
        // ❌ Id should NEVER come from client
        // public string Id { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        // Optional at signup (can be empty)
        public string Prefix { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }

        // REQUIRED – decides Doctor / Organizer
        [Required]
        public string UserRole { get; set; }   // "Doctor" | "Organizer"

        // Derived from UserRole, but accepted for backward compatibility
        public bool Organization { get; set; }
    }
    public class ProfessionalExperience
    {
        // Employer / Organization / Hospital
        public string Employer { get; set; }

        // Start Month/Year (MM/YY)
        public string StartDate { get; set; }

        // End Month/Year (MM/YY) – can be "Present"
        public string EndDate { get; set; }

        // Designation / Role
        public string Designation { get; set; }

        // Work Description
        public string Description { get; set; }
    }

}
