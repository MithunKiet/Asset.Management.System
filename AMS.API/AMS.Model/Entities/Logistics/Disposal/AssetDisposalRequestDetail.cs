using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Logistics.Disposal
{
    public class AssetDisposalRequestDetail
    {
        public int Id { get; set; }
        public int HeaderId { get; set; }
        public int AssetInventoryId { get; set; }
        public int? RepairMaintenanceItemId { get; set; }
        public string? Remarks { get; set; }
        public string? Status { get; set; }
        public int? ApprovalStageId { get; set; }
        public DateTime? DisposedDate { get; set; }
        public int? DisposedBy { get; set; }

        public bool IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
