using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views
{
    public class ViewAspNetUsers
    {
        public int Id { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsDeleted { get; set; }
        public string FullName { get; set; }
        public int? DesignationId { get; set; }
        public string DesignationName { get; set; }
        public string ReportingUserDesignationName { get; set; }
        public string Gender { get; set; }
        public string PersonalPhoneNumber { get; set; }
        public string PersonalEmail { get; set; }
        public string ProfilePicture { get; set; }
        public string Grade { get; set; }
        public string NewExternalPosition { get; set; }
        public int? OrganizationId { get; set; }
        public string Organization { get; set; }
        public int? RegionId { get; set; }
        public int? BranchId { get; set; }
        public int? DivisionId { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? ReportingUserId { get; set; }
        public int? LocationId { get; set; }
        public DateTime? LastActive { get; set; }
        public bool IsActive { get; set; }
        public bool IsRemember { get; set; }
        public string OTP { get; set; }
        public DateTime? OTPExpirationTime { get; set; }
        public string Remarks { get; set; }
        public string UserName { get; set; }
        public string NormalizedUserName { get; set; }
        public string Email { get; set; }
        public string NormalizedEmail { get; set; }
        public bool EmailConfirmed { get; set; }
        public string PasswordHash { get; set; }
        public string SecurityStamp { get; set; }
        public string ConcurrencyStamp { get; set; }
        public string PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public DateTime? LockoutEnd { get; set; }
        public bool LockoutEnabled { get; set; }
        public int AccessFailedCount { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string LocationName { get; set; }
        public string BranchName { get; set; }
        public string PayRoleType { get; set; }
        public string PreviouslyHeldBy { get; set; }
        public DateTime? DOJ { get; set; }
    }
}
