using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Asset
{
    public record AssetFilterDataDto
    {
        public int? BranchId { get; set; }
        public int? LocationId { get; set; }
        public int? AssetId { get; set; }
        public int? BrandId { get; set; }
        public int? ModelId { get; set; }
        public int? DepartmentId { get; set; }
        public string AdminAssetCode { get; set; }
        public string SerialNumber { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int? EmpTypeId { get; set; } 

    }
}
