using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class DatacardInventoryParams : PaginationParams
    {
        // Basic Info
        public string AccountNo { get; set; } = string.Empty;
        public string ServiceProvider { get; set; } = string.Empty;
        public string DatacardNumber { get; set; } = string.Empty;
        public string SimNumber { get; set; } = string.Empty;
        public string Rental { get; set; } = string.Empty;
        public string ConnectionType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsAssigned { get; set; }

        // Assigned User Info
        public string WorkdayId { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string LastAssignedUser { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string HRPosition { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string PreviouslyUser { get; set; } = string.Empty;
        public string ReturnedToUser { get; set; } = string.Empty;

        // Organizational Info
        public string Department { get; set; } = string.Empty;
        public string Organization { get; set; } = string.Empty;
        //public string Status { get; set; } = string.Empty;

        // Date Fields
        public DateTime? DateofIssue { get; set; }
        public DateTime? SuspendedDate { get; set; }
        public DateTime? AllocatedDate { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        // Boolean Field
        public int? IsActive { get; set; }
        public string IsActiveStatus { get; set; }
        public string Branch { get; set; }
        public string Location { get; set; }

        public string AssetCondition { get; set; } = string.Empty;
    }

}
