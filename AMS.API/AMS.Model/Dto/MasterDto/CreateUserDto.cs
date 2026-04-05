using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MasterDto
{
    public class CreateUserDto
    {
        #region Identifiers
        public int Id { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        #endregion

        #region Personal Information
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string PersonalPhoneNumber { get; set; }
        public string PersonalEmail { get; set; }
        public string ProfilePicture { get; set; }
        public string Grade { get; set; }
        #endregion

        #region Employment Details
        public int NewExternalPosition { get; set; }
        public int PayRoleType { get; set; }
        public string ApplicationUserRole { get; set; }
        

        [JsonConverter(typeof(IsoDateTimeConverter))]
        public DateTime? DOJ { get; set; }

        public int? UserType { get; set; }
        public int? LicenseTypeId { get; set; }
        #endregion

        #region Organization Structure
        public int? OrganizationId { get; set; }
        public int? RegionId { get; set; }
        public int? WarehouseId { get; set; }
        public int? BranchId { get; set; }
        public int? DivisionId { get; set; }
        public int? DepartmentId { get; set; }
        public int? DesignationId { get; set; }
        public int? ReportingUserId { get; set; }
        public int? LocationId { get; set; }
        #endregion

        #region Grouping & Role Info
        public List<int> Grouping { get; set; }
        public string CSVGrouping { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        #endregion

        #region Status & Display
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; } = 0;
        #endregion

        #region Display Names
        public string DesignationName { get; set; }
        public string DepartmentName { get; set; }
        public string BranchName { get; set; }
        public string LocationName { get; set; }
        public string RegionName { get; set; }
        public string LicenseTypeName { get; set; }
        #endregion

        #region Reporting User Info
        public string ReportingUserName { get; set; }
        public int? ReportingUserDesignationId { get; set; }
        public string ReportingUserHRPosition { get; set; }
        #endregion

        #region History
        public int? PreviouslyHeldBy { get; set; }
        public string PreviouslyUser { get; set; }
        #endregion
    }
}
