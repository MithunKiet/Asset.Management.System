using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Asset
{
    public record AssetDataDto
    {
        public int Id { get; set; }
        public string Asset { get; set; }
        public string AssetType { get; set; }
        public string AssetCategory { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string AdminAssetCode { get; set; }
        public string DepartmentAssetCode { get; set; }
        public string SerialNumber { get; set; }
        public string Branch { get; set; }
        public string Location { get; set; }
        public string Department { get; set; }
        public string Region { get; set; }
        public string Vendor { get; set; }
        public string VendorSAPCode { get; set; }
        public string Warehouse { get; set; }
        public string FixSpace { get; set; }
        public string PlantCode { get; set; }
        public string AssetCondition { get; set; }
        public string AssetStatus { get; set; }
        public string Status { get; set; }
        public string Ownership { get; set; }
        public string AcquisitionType { get; set; }
        public string SAPCode { get; set; }
        public string OASCode { get; set; }
        public string Quantity { get; set; }
        public string PurchaseDate { get; set; }
        public string EndOfLifeDate { get; set; }
        public string OriginalValue { get; set; }
        public string Warranty { get; set; }
        public string UsefulLifeYears { get; set; }
        public string UsageStatus { get; set; }
        public string Remark { get; set; }
        public string LastUserId { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string LastAssignedUser { get; set; }
        public string EMail { get; set; }
        public string HRPosition { get; set; }
        public string ContactNumber { get; set; }
        public string AllocatedDate { get; set; }
        public string PreviouslyUser { get; set; }
    }
}
