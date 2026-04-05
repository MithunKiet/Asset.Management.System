using AMS.Model.Dto.MasterDto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
   public class ViewAspNetUsersDto
    {
        public int Id { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string PersonalPhoneNumber { get; set; }
        public string PersonalEmail { get; set; }
        public string OfficialEmail { get; set; }
        public string ProfilePicture { get; set; }
        public string Grade { get; set; }
        public int NewExternalPosition { get; set; }
        public string NewExternalPositionText { get; set; }
        public int? OrganizationId { get; set; }
        public string Organization { get; set; }
        public int? RegionId { get; set; }
        public string RegionName { get; set; }
        public int? WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public string WarehouseCode { get; set; }
        public int? BranchId { get; set; }
        public int? DivisionId { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? DesignationId { get; set; }
        public int? ReportingUserId { get; set; }
        public int? LocationId { get; set; }
        public DateTime? LastActive { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int? IsRemember { get; set; }
        public int? OTP { get; set; }
        public DateTime? OTPExpirationTime { get; set; }
        public string Remarks { get; set; }
        public string UserName { get; set; }
        public string NormalizedUserName { get; set; }
        public string Email { get; set; }
        public string NormalizedEmail { get; set; }
        public bool? EmailConfirmed { get; set; }
        public string PasswordHash { get; set; }
        public string SecurityStamp { get; set; }
        public string ConcurrencyStamp { get; set; }
        public string PhoneNumber { get; set; }
        public bool? PhoneNumberConfirmed { get; set; }
        public bool? TwoFactorEnabled { get; set; }
        public DateTime? LockoutEnd { get; set; }
        public bool LockoutEnabled { get; set; }
        public int? AccessFailedCount { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string LocationName { get; set; }
        public string BranchName { get; set; }
        public int? PayRoleType { get; set; }
        public int? PreviouslyHeldBy { get; set; }
        public DateTime? DOJ { get; set; }

        public string FullName { get; set; }
        public string DesignationName { get; set; }
        public string Grouping { get; set; }

       // public List<int> GroupingIds { get; set; } = new();

        public string LicenseTypeName { get; set; }
        public int? LicenseTypeId { get; set; }
        // public string ReportingUserName { get; set; }
        public string ReportingUserDesignationName { get; set; }
        //public IList<string> UserTypeName { get; set; }
       

        public List<UserRolesDto> Roles { get; set; }
        [NotMapped]
        public List<UserGroupEmailMappingDto> UserGroups { get; set; }



    }
}
