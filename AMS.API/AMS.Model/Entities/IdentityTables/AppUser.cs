using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.IdentityTables
{
    public class AppUser : IdentityUser<int>
    {
        // ─────────────────────────────
        // Work Identifiers
        // ─────────────────────────────
        [MaxLength(50)]
        public string WorkdayId { get; set; }

        [MaxLength(50)]
        public string EmployeeCode { get; set; }

        // ─────────────────────────────
        // Personal Information
        // ─────────────────────────────
        [MaxLength(100)]
        public string FirstName { get; set; }

        [MaxLength(100)]
        public string LastName { get; set; }

        [MaxLength(10)]
        public string Gender { get; set; }

        [MaxLength(15)]
        public string PersonalPhoneNumber { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string PersonalEmail { get; set; }
        [MaxLength(100)]
        [EmailAddress]
        public string OfficialEmail { get; set; }
        public string ProfilePicture { get; set; } // File path or URL

        // ─────────────────────────────
        // Job and Position Information
        // ─────────────────────────────
        [MaxLength(50)]
        public string Grade { get; set; }

        public int NewExternalPosition { get; set; }

        // ─────────────────────────────
        // Organizational Hierarchy
        // ─────────────────────────────
        public int? OrganizationId { get; set; }
        public int? RegionId { get; set; }
        public int? BranchId { get; set; }
        public int? DivisionId { get; set; }
        public int? DepartmentId { get; set; }
        public int? DesignationId { get; set; }
        public int? ReportingUserId { get; set; }
        public int? LocationId { get; set; }
        public int? LicenseTypeId { get; set; }

        // ─────────────────────────────
        // System Status
        // ─────────────────────────────
        public DateTime LastActive { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public int IsRemember { get; set; }

        // ─────────────────────────────
        // Security and Access
        // ─────────────────────────────
        public int? OTP { get; set; }
        public DateTime? OTPExpirationTime { get; set; } = DateTime.Now;

        // ─────────────────────────────
        // Metadata and Audit Trail
        // ─────────────────────────────
        public string Remarks { get; set; }
        public string Grouping { get; set; }
        public DateTime? DOJ { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int PayRoleType { get; set; }
        public int? PreviouslyHeldBy { get; set; }
        public string RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        // ─────────────────────────────
        // Navigation Properties
        // ─────────────────────────────
        public ICollection<AppUserRole> UserRoles { get; set; } = new List<AppUserRole>();
    }

}
