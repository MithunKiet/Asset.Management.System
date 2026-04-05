using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Asset
{
    public class AssetInventoryVerificationSummaryDto
    {
        public int Id { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime YearMonth { get; set; }
        public int OrganizationId { get; set; }
        public int DepartmentId { get; set; }
        public int VerifiedByUserId { get; set; }
        public string FullName { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public int RegionId { get; set; }
        public string RegionName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public string WarehouseCode { get; set; }
        public string Status { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}
