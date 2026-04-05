using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging.Logistics
{
    public class DisposalParams: PaginationParams
    {
        public string RequestNumber { get; set; }
        public DateTime? RequestDate { get; set; }

        public string RequesterName { get; set; }
        public string RequesterWorkdayId { get; set; }

        public string WarehouseName { get; set; }

        public string Asset { get; set; }
        public string AcquisitionType { get; set; }
        public string SerialNumber { get; set; }
        public string Branch { get; set; }
        public string Model { get; set; }

        public string Status { get; set; }

        public string StageName { get; set; }

        public DateTime? InspectionDate { get; set; }
        public string Problem { get; set; }
        public string Part { get; set; }
        public string Repairable { get; set; }

        public string Remarks { get; set; }


        // ↓ These belong to Repair module but kept
        public string RepairStatus { get; set; }
        public DateTime? RepairDate { get; set; }
        public decimal? RepairCost { get; set; }

    }
}
