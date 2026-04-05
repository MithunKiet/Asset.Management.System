using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
   public class ViewUserDto
    {
        public int Id { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string PersonalPhoneNumber { get; set; }
        public string PersonalEmail { get; set; }
        public string ProfilePicture { get; set; }
        public string Grade { get; set; }
        public int? NewExternalPosition { get; set; }
        public int? OrganizationId { get; set; }
        public int? RegionId { get; set; }
        public int? BranchId { get; set; }
        public int? DivisionId { get; set; }
        public int? DepartmentId { get; set; }
        public int? DesignationId { get; set; }
        public int? ReportingUserId { get; set; }
        public int? LocationId { get; set; }
        public int? UserType { get; set; }
        public string UserTypeName { get; set; }

        
        public bool IsActive { get; set; }




        public string Password { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }

        // For DesignationName
        public string DesignationName { get; set; }
        public int PayRoleType { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public DateTime? DOJ { get; set; }

    }
}
