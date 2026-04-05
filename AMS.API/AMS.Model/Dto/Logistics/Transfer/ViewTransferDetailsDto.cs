using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Transfer
{
    public class ViewTransferDetailsDto
    {
        public int Id { get; set; }
        public int TransferHeaderId { get; set; }
        public string RequestNumber { get; set; }
        public DateTime? RequestDate { get; set; }
        public string HeaderStatus { get; set; }
        public bool HeaderIsActive { get; set; }
        public int DepartmentId { get; set; }
        public int OrganizationId { get; set; }

        public int AssetInventoryId { get; set; }
        public string Asset { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string AdminAssetCode { get; set; }
        public string DepartmentAssetCode { get; set; }
        public int? DepartmentAssetCodeNumeric { get; set; }
        public string SerialNumber { get; set; }
        public string SAPCode { get; set; }

        public int FromWarehouseId { get; set; }
        public string FromWarehouseName { get; set; }
        public string FromWarehousePlantCode { get; set; }

        public int ToWarehouseId { get; set; }
        public string ToWarehouseName { get; set; }
        public string ToWarehousePlantCode { get; set; }

        public int? ApprovedBy { get; set; }
        public string ApproverWorkdayId { get; set; }
        public string ApproverName { get; set; }
        public DateTime? ApprovalDate { get; set; }

        public string LRNumber { get; set; }
        public DateTime? LRDate { get; set; }
        public string InvoiceOrChallanNo { get; set; }
        public string DocumentPath { get; set; }
        public string DocumentName { get; set; }
        public string Remarks { get; set; }

        public string Status { get; set; }
        public DateTime? AcceptanceDate { get; set; }
        public int AcceptanceBy { get; set; }
         

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }
        public string RequesterWorkdayId { get; set; }
        public string RequesterName { get; set; }
        public DateTime? CreatedDate { get; set; }

        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
