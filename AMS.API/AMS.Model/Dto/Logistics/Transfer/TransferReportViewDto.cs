using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Transfer
{
   public class TransferReportViewDto
    {
       
        public long Id { get; set; }

        public string RequestNumber { get; set; }
        public DateTime? RequestDate { get; set; }   // SAME AS ENTITY (not nullable)

        public string HeaderStatus { get; set; }

        public string Asset { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public string AdminAssetCode { get; set; }
        public string DepartmentAssetCode { get; set; }
         

        public string SerialNumber { get; set; }
        public string SAPCode { get; set; }

        public string FromWarehouseName { get; set; }
        public string FromWarehousePlantCode { get; set; }

        public string ToWarehouseName { get; set; }
        public string ToWarehousePlantCode { get; set; }

        public string ApproverName { get; set; }
        public DateTime? ApprovalDate { get; set; } // SAME

        public string LRNumber { get; set; }
        public DateTime? LRDate { get; set; }

        public string InvoiceOrChallanNo { get; set; }

        public string DocumentPath { get; set; }
        public string DocumentName { get; set; }

        public string Remarks { get; set; }

        public string Status { get; set; }

        public DateTime? AcceptanceDate { get; set; } // SAME

        public string RequesterName { get; set; }

        public bool? IsDeleted { get; set; }   // SAME
    }
}
