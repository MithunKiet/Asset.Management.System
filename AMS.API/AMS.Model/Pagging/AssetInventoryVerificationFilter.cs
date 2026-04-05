using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class AssetInventoryVerificationFilter: PaginationParams
    {
        public string ReferenceNumber { get; set; }
        public string YearMonth { get; set; }
        public string FullName { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string RegionName { get; set; }
        public string BranchName { get; set; }
        public string LocationName { get; set; }
        public string WarehouseName { get; set; }
        public string WarehouseCode { get; set; }
        public string Status { get; set; }
    }
}
