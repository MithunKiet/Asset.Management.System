using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views.Logistics.Disposal
{
    public class AssetDisposalRequestDetailView
    {
        public long Id { get; set; }
        public long HeaderId { get; set; }
        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public string OASCode { get; set; }

        public string RequesterName { get; set; }
        public string RequesterWorkdayId { get; set; }

        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }

        public int AssetInventoryId { get; set; }
        public int AssetMasterId { get; set; }

        public string Asset { get; set; }
        public string AcquisitionType { get; set; }
        public string SerialNumber { get; set; }
        public string Branch { get; set; }
        public string Model { get; set; }

        public string Status { get; set; }
        public int ApprovalStageId { get; set; }
        public string StageName { get; set; }

        public DateTime? InspectionDate { get; set; }
        public string Problem { get; set; }
        public string Part { get; set; }

        public string Repairable { get; set; }

        public string Remarks { get; set; }

        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedDate { get; set; }
        public long? DeletedBy { get; set; }
    }
}
