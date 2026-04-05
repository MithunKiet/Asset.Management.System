using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Datacard
{
    public record DatacardViewDto
    {
            public int DataTranId { get; set; }
            public int Id { get; set; }
            public string ServiceProvider { get; set; }
            public string AccountNo { get; set; }
            public string DatacardNumber { get; set; }
            public string SimNumber { get; set; }
            public decimal? Rental { get; set; }
            public string ConnectionType { get; set; }
            public DateTime? DateofIssue { get; set; }
            public DateTime? SuspendedDate { get; set; }
            public bool IsAssigned { get; set; }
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
            public int? PreviouslyUserId { get; set; }
            public int? StatusId { get; set; }
            public string Status { get; set; }
            public string PreviouslyUser { get; set; }
            public DateTime? ReturnedDate { get; set; }
            public int? ReturnedToUserId { get; set; }
            public string ReturnedToUser { get; set; }
            public int? ConditionId { get; set; }
            public string AssetCondition { get; set; }
            public int? DepartmentId { get; set; }
            public string Department { get; set; }
            public int? OrganizationId { get; set; }
            public string Organization { get; set; }
            public string Branch { get; set; }
            public string Location { get; set; }
            public bool IsActive { get; set; }
        

    }
}
