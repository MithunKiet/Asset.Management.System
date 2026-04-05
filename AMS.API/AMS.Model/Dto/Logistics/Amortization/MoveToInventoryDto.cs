using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
    public record MoveToInventoryDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "DetailId must be greater than 0.")]
        public int DetailId { get; set; }
        public int? AssetId { get; set; }
        public int? BrandId { get; set; }
        public int? ModelId { get; set; }
        public string SerialNumber { get; set; }
        public string PurchaseDate { get; set; }
        public int? Quantity { get; set; }
        public decimal? OriginalValue { get; set; }
        public int? Warranty { get; set; }
    }
}
