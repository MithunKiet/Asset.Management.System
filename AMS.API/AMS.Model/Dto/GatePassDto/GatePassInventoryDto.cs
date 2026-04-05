using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class GatePassInventoryDto
    {
        public int? Id { get; set; }
        public string Model { get; set; } = string.Empty;
        public DateTime? PurchaseDate { get; set; }
        public DateTime? ReturnableDate { get; set; }
        public string VendorName { get; set; }
        public string VendorAddress { get; set; }
        public string Remark { get; set; }
        public string Through { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
        public string PickupBy { get; set; } = string.Empty;
        public int FromlocationId { get; set; }
        public int TolocationId { get; set; }


        // Employee Data
        public int UserId { get; set; }
        public long PickupContactNo { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string WorkdayId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;

        // Selected Assets (List)
        public List<SelectedGatePassAssetDto> SelectedAssets { get; set; } = new();
    }

}
