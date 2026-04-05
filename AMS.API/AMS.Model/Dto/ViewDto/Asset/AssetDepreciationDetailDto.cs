using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Asset
{
    public record AssetDepreciationDetailDto
    {
        public int AssetInventoryId { get; set; }
        public string SerialNumber { get; set; }
        public int? UsefulLifeYears { get; set; }
        public decimal? OriginalValue { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? DepreciableAmount { get; set; }
        public decimal? ScrapValue { get; set; }
        public DateTime? CurrentDate { get; set; }
        public int? UsedLifeDays { get; set; }
        public int? TotalUsefulLifeDays { get; set; }
        public decimal? PerDayDepreciation { get; set; }
        public decimal? TotalDepreciation { get; set; }
        public decimal? WrittenDownValue { get; set; }
        public decimal? MaxWrittenDownOrScrapValue { get; set; }
    }

}
