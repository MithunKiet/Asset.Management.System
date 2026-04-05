using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class VW_GatePassSummary
    {
        public int GatePassId { get; set; }
        public string GatePassNumber { get; set; }
        public string Model { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string VendorName { get; set; }
        public string VendorAddress { get; set; }
        public string Remark { get; set; }
        public string Through { get; set; }
        public string Purpose { get; set; }
        public string PickupBy { get; set; }
        public long? PickupContactNo { get; set; }
        public DateTime? ReturnableDate { get; set; }

        public int FromlocationId { get; set; }
        public int TolocationId { get; set; }
        public string FromlocationName { get; set; }
        public string TolocationName { get; set; }

        public string CurrentStatus { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string AssetsJson { get; set; }
        public string ApprovalsJson { get; set; }
        public bool IsActive { get; set; }
    }
}
