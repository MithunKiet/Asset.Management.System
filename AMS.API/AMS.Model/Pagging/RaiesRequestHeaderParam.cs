using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class RaiesRequestHeaderParam : PaginationParams
    {
        public string RequestNumber { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public string DepartmentHOD { get; set; }
        public string DepartmentalApprovalStatus { get; set; }
        //public DateTime? DepartmentalApprovalDate { get; set; }
        public string ITHOD { get; set; }
        public string ITDepartmentHODApprovalStatus { get; set; }
        //public DateTime? ITDepartmentHODApprovalDate { get; set; }
        public bool IsActive { get; set; } = true;
        public string Organization { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
  
    }
}
