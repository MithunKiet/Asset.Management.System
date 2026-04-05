using AMS.Model.Pagging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class GatePassListParam :PaginationParams
    {
        public int GatePassId { get; set; }

        public string GatePassNumber { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;

        public DateTime? PurchaseDate { get; set; }

        public string VendorName { get; set; } = string.Empty;
        public string VendorAddress { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;

        public string Purpose { get; set; } = string.Empty;
        public string Through { get; set; } = string.Empty;
        public string PickupBy { get; set; } = string.Empty;
        public int FromlocationId { get; set; }
        public int TolocationId { get; set; }

        public string FromlocationName { get; set; } = string.Empty;
        public string TolocationName { get; set; } = string.Empty;
        public long PickupContactNo { get; set; } 
        public DateTime? ReturnableDate { get; set; }
        //public string EmployeeName { get; set; } = string.Empty;
        //public string EmployeeCode { get; set; } = string.Empty;
        //public string WorkdayId { get; set; } = string.Empty;

        public DateTime? CreatedDate { get; set; }

        public string CurrentStatus { get; set; } = string.Empty;

        public int AssetCount { get; set; }
    }
}
