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
}
