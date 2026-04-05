using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views.Logistics.TransferAsset
{
    public class TransferDetailsView
    {
        //public long? Id { get; set; }
        //public long ?TransferHeaderId { get; set; }
        //public string RequestNumber { get; set; }
        //public DateTime RequestDate { get; set; }
        //public string HeaderStatus { get; set; }
        //public bool? HeaderIsActive { get; set; }
        //public int? DepartmentId { get; set; }
        //public int? OrganizationId { get; set; }
        //public int? AssetInventoryId { get; set; }
        //public string Asset { get; set; }
        //public string Brand { get; set; }
        //public string Model { get; set; }
        //public string AdminAssetCode { get; set; }
        //public string DepartmentAssetCode { get; set; }
        //public string DepartmentAssetCodeNumeric { get; set; }
        //public string SerialNumber { get; set; }
        //public string SAPCode { get; set; }

        //public int? FromWarehouseId { get; set; }
        //public string FromWarehouseName { get; set; }
        //public string FromWarehousePlantCode { get; set; }

        //public int? ToWarehouseId { get; set; }
        //public string ToWarehouseName { get; set; }
        //public string ToWarehousePlantCode { get; set; }

        //public long ? ApprovedBy { get; set; }
        //public string ApproverWorkdayId { get; set; }
        //public string ApproverName { get; set; }
        //public DateTime? ApprovalDate { get; set; }

        //public string LRNumber { get; set; }
        //public DateTime? LRDate { get; set; }
        //public string InvoiceOrChallanNo { get; set; }
        //public string DocumentPath { get; set; }
        //public string DocumentName { get; set; }
        //public string Remarks { get; set; }

        //public string Status { get; set; }
        //public DateTime? AcceptanceDate { get; set; }
        //public long? AcceptanceBy { get; set; }

        //public bool? IsActive { get; set; }
        //public long? CreatedBy { get; set; }
        //public string RequesterWorkdayId { get; set; }
        //public string RequesterName { get; set; }
        //public DateTime? CreatedDate { get; set; }

        //public long? UpdatedBy { get; set; }
        //public DateTime? UpdatedDate { get; set; }

        //public bool IsDeleted { get; set; }
        //public long? DeletedBy { get; set; }
        //public DateTime? DeletedDate { get; set; }

        public long Id { get; set; }
        public long TransferHeaderId { get; set; }

        public string RequestNumber { get; set; }
        public DateTime? RequestDate { get; set; }

        public string HeaderStatus { get; set; }
        public bool HeaderIsActive { get; set; }

        public int DepartmentId { get; set; }
        public int OrganizationId { get; set; }

        public int AssetInventoryId { get; set; }

        // Asset Information
        public string Asset { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public string AdminAssetCode { get; set; }
        public string DepartmentAssetCode { get; set; }
        public long? DepartmentAssetCodeNumeric { get; set; }

        public string SerialNumber { get; set; }
        public string SAPCode { get; set; }

        // Warehouse From
        public int FromWarehouseId { get; set; }
        public string FromWarehouseName { get; set; }
        public string FromWarehousePlantCode { get; set; }

        // Warehouse To
        public int ToWarehouseId { get; set; }
        public string ToWarehouseName { get; set; }
        public string ToWarehousePlantCode { get; set; }

        // Approver Info
        public long? ApprovedBy { get; set; }
        public string ApproverWorkdayId { get; set; }
        public string ApproverName { get; set; }
        public DateTime? ApprovalDate { get; set; }

        // Logistics
        public string LRNumber { get; set; }
        public DateTime? LRDate { get; set; }
        public string InvoiceOrChallanNo { get; set; }

        // Document
        public string DocumentPath { get; set; }
        public string DocumentName { get; set; }

        public string Remarks { get; set; }
        public string Status { get; set; }

        public DateTime? AcceptanceDate { get; set; }
        public long? AcceptanceBy { get; set; }

        public bool IsActive { get; set; }

        // Created / Updated / Deleted
        public long CreatedBy { get; set; }
        public string RequesterWorkdayId { get; set; }
        public string RequesterName { get; set; }
        public DateTime? CreatedDate { get; set; }

        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public bool IsDeleted { get; set; }
        public long? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }

    }
}
