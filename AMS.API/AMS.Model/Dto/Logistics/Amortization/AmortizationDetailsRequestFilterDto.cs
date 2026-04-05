using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
    public class AmortizationDetailsRequestFilterDto
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Status { get; set; } = "Pending";
        [JsonIgnore]
        public bool? IsAmortized { get; set; }
        public string SearchTxt { get; set; }
    }
}
