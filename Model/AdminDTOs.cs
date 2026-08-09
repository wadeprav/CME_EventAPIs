using System;
using System.ComponentModel.DataAnnotations;

namespace CME.Model
{
    public class AdminDashboardSummaryDto
    {
        public long TotalUsers { get; set; }
        public long ActiveUsers { get; set; }
        public long PendingUsers { get; set; }
        public long TotalDoctors { get; set; }
        public long TotalOrganizers { get; set; }
        public long TotalAdmins { get; set; }
        public long TotalCMEs { get; set; }
        public long ActiveCMEs { get; set; }
        public long TotalRegistrations { get; set; }
        public long TotalCreditsIssued { get; set; }
    }

    public class UpdateUserRoleDto
    {
        [Required]
        public string UserId { get; set; }

        [Required]
        public string NewRole { get; set; }

        public string UpdatedBy { get; set; }
    }

    public class ToggleCMEStatusDto
    {
        [Required]
        public string CMEId { get; set; }

        public bool IsActive { get; set; }

        public string UpdatedBy { get; set; }
    }

    // ======================================================
    // ADMIN USER CRUD DTOs
    // ======================================================
    public class AdminCreateUserDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string Prefix { get; set; } = "Dr";
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public string UserRole { get; set; } = "Doctor";
        public string Specialization { get; set; }
        public string HospitalOrClinic { get; set; }
        public string LicenseNumber { get; set; }
        public string OrganizationName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public bool IsActive { get; set; } = true;
        public string AdminEmail { get; set; }
    }

    public class AdminUpdateUserDto
    {
        [Required]
        public string Id { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string Prefix { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public string UserRole { get; set; }
        public string Specialization { get; set; }
        public string HospitalOrClinic { get; set; }
        public string LicenseNumber { get; set; }
        public string OrganizationName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public bool? IsActive { get; set; }
        public string AdminEmail { get; set; }
    }

    // ======================================================
    // ADMIN REGISTRATION CRUD DTOs
    // ======================================================
    public class AdminCreateRegistrationDto
    {
        [Required]
        public string CMEId { get; set; }

        [Required, EmailAddress]
        public string EmailId { get; set; }

        public string PaymentStatus { get; set; } = "Confirmed";
        public string ModeOfPayment { get; set; } = "NetBanking";
        public string TransactionId { get; set; }
        public double AmountPaid { get; set; } = 0;
        public bool IsCMEAttended { get; set; } = false;
        public string AdminEmail { get; set; }
    }

    public class AdminUpdateRegistrationDto
    {
        [Required]
        public string RegistrationId { get; set; }

        public string CMEId { get; set; }
        public string EmailId { get; set; }
        public string PaymentStatus { get; set; }
        public string Status { get; set; }
        public string ModeOfPayment { get; set; }
        public string TransactionId { get; set; }
        public bool? IsCMEAttended { get; set; }
        public string AdminEmail { get; set; }
    }
}
