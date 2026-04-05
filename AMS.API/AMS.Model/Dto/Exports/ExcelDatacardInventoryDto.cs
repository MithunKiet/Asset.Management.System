using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Exports
{
    public record ExcelDatacardInventoryDto
    {
        public string ServiceProvider { get; set; }
        public long DatacardNumber { get; set; }
        public string SimNumber { get; set; }
        public string AccountNo { get; set; }
        public int Rental { get; set; }
        public string ConnectionType { get; set; }
        public DateTime DateofIssue { get; set; }
        public DateTime? SuspendedDate { get; set; }

        public bool IsAssigned { get; set; }
        public string LastAssignedUser { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string Email { get; set; }
        public string HRPosition { get; set; }
        public string ContactNumber { get; set; }
        public DateTime? AllocatedDate { get; set; }

        public string PreviouslyUser { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public string ReturnedToUser { get; set; }

        public string Status { get; set; }
        public string Department { get; set; }
        public string Organization { get; set; }

        public int IsActive { get; set; }
        public string IsActiveStatus { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public string AssetCondition { get; set; }
    }
}
