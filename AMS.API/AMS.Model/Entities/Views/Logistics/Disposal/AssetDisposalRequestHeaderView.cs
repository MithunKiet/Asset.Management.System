using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views.Logistics.Disposal
{
    public class AssetDisposalRequestHeaderView
    {
        public long Id { get; set; }
        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public string? OASCode { get; set; }
        public string Status { get; set; }
        public int ApprovalStageId { get; set; }

        public int DepartmentId { get; set; }
        public string Department { get; set; }

        public int OrganizationId { get; set; }
        public string Organization { get; set; }

        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public string WarehouseCode { get; set; }

        public bool IsActive { get; set; }

        public long? CreatedBy { get; set; }
        public string CreatedName { get; set; }
        public string WorkdayId { get; set; }
        public DateTime CreatedDate { get; set; }

        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public bool IsDeleted { get; set; }

        public long? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
