using AMS.Model.Dto.Logistics.Disposal;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
    public class AmortizationDetailsRequestDto
    {
        public IFormFileCollection Files { get; set; }
        [JsonIgnore]
        public string MetaDataRaw { get; set; } = string.Empty;

        [NotMapped]
        public List<AmortizationDetailsWithOAS> MetaData
            => string.IsNullOrEmpty(MetaDataRaw)
                ? []
                : JsonConvert.DeserializeObject<List<AmortizationDetailsWithOAS>>(MetaDataRaw);
        [JsonIgnore] public string AppBaseUrl { get; set; } = string.Empty;
        [JsonIgnore] public string ContentRootPath { get; set; } = string.Empty;
    }



    public class AmortizationDetailsWithOAS
    {
        public int DetailId { get; set; }
        public string OASCode { get; set; }
        public int VendorId { get; set; }
        public decimal Amount { get; set; }
        public int Installment { get; set; }
    }
}
