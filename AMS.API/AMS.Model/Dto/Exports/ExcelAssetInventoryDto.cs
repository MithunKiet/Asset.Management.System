using AMS.Model.Dto.ViewDto.Asset;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Exports
{
    public record ExcelAssetInventoryDto: AssetDepreciationDetailDto
    {
        public int Id { get; set; }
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
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string LastAssignedUser { get; set; }
        public string Email { get; set; }
        public string HrPosition { get; set; }
        public string ContactNumber { get; set; }
        public DateTime? AllocatedDate { get; set; }
        public string PreviouslyUser { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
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
