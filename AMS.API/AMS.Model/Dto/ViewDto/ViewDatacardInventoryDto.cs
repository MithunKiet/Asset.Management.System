using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public record ViewDatacardInventoryDto
    {
        public int Id { get; set; }
        public string ServiceProvider { get; set; }
        public long DatacardNumber { get; set; }
        public string SimNumber { get; set; }
        public string AccountNo { get; set; }
        public int Rental { get; set; }
        public string ConnectionType { get; set; }
        public DateTime? DateofIssue { get; set; }
        public DateTime? SuspendedDate { get; set; }

        // Current Assigned User
        public int? LastUserId { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string LastAssignedUser { get; set; }
        public string Email { get; set; }
        public int? DesignationId { get; set; }
        public string HRPosition { get; set; }
        public string ContactNumber { get; set; }
        public DateTime? AllocatedDate { get; set; }
        public int? UserDatacardTransactionId { get; set; }

        // Previously Assigned User
        public int? PreviouslyUserId { get; set; }
        public string PreviouslyUser { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public int? ReturnedToUserId { get; set; }
        public string ReturnedToUser { get; set; }

        // Organization Info
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public int OrganizationId { get; set; }
        public string Organization { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public bool IsAssigned { get; set; }

        // Record Info
        public int? IsActive { get; set; }
        public string IsActiveStatus { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public int? ConditionId { get; set; }
        public string AssetCondition { get; set; }
        public string Branch { get; set; }
        public string Location { get; set; }

    }

}
