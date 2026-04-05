using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class AssetInventoryApprovalParams : PaginationParams
    {
        // Header (Verification Header)
        public string ReferenceNumber { get; set; }
        public string YearMonth { get; set; }
        public string HeaderStatus { get; set; }
        
        // Asset (Inventories Master)
        public string Asset { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string SAPCode { get; set; }
        public string SerialNumber { get; set; }
        public string Branch { get; set; }
        public string Location { get; set; }
        public string Region { get; set; }
        public string Warehouse { get; set; }
        public string Vendor { get; set; }
        public string AssetCondition { get; set; }
        public string Ownership { get; set; }
        public string AcquisitionType { get; set; }
        public int Offset { get; set; }
       [JsonIgnore] public int VerifiedByUserId { get; set; }


    }

}
