using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Exports
{
    public class ExcelAssetInventoryLogisticDto
    {
        public int Id { get; set; }
        public string Ownership { get; set; }
        public string AcquisitionType { get; set; }
        public string OwnershipCode { get; set; }
        public string Warehouse { get; set; }
        public string FixSpace { get; set; }
        public string Vendor { get; set; }
        public string VendorSAPCode { get; set; }
        public string SAPCode { get; set; }
        public string AdminAssetCode { get; set; }
        public string DepartmentAssetCode { get; set; }
        public string OASCode { get; set; }
        public string Status { get; set; }
        public string AssetStatus { get; set; }
        public string Asset { get; set; }
        public string Branch { get; set; }
        public string Location { get; set; }
        public string Department { get; set; }
         
        public string Brand { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public int Quantity { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? EndOfLifeDate { get; set; }
        public string EndOfLifeStatus { get; set; }
        public decimal OriginalValue { get; set; }
        public int? Warranty { get; set; }
        public string AssetCondition { get; set; }
        public string Remark { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
