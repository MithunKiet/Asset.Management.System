using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Logistics.TransferAsset
{
    public class TransferDetail
    {
        public long Id { get; set; }
        public long TransferHeaderId { get; set; }
        public int AssetInventoryId { get; set; }
        public int FromWarehouseId { get; set; }
        public int ToWarehouseId { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string LRNumber { get; set; }
        public DateTime? LRDate { get; set; }
        public string InvoiceOrChallanNo { get; set; }
        public string DocumentPath { get; set; }
        public string DocumentName { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; }
        public bool IsActive { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public long? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
