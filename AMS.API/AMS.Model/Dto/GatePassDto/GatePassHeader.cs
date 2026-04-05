using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class GatePassHeader
    {
        public int Id { get; set; }
        public string Model { get; set; } = string.Empty;
        public DateTime? PurchaseDate { get; set; }
        public int VendorId { get; set; }
        public string Through { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;

        // Employee Info
        public int UserId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string WorkdayId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public ICollection<GatePassAsset> GatePassAssets { get; set; }
    }

}
