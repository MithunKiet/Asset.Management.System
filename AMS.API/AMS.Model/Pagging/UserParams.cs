using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class UserParams : PaginationParams
    {
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string FirstName { get; set; }
        public string DepartmentName { get; set; }
        public string BranchName { get; set; }
        public string LocationName { get; set; }
        public string DesignationName { get; set; }
        public string PersonalEmail { get; set; }
        public string UserName { get; set; }
        public string PersonalPhoneNumber { get; set; }
        public string Gender { get; set; }
        public string NewExternalPositionText { get; set; }
        public string ReportingUserDesignationName { get; set; }
        public string FullName { get; set; }
        public string LicenseTypeName { get; set; }


    }
}
