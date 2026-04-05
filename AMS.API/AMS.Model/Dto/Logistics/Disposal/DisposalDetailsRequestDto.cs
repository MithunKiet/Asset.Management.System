using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Disposal
{
    public class DisposalDetailsRequestDto
    {
        public IFormFileCollection Files { get; set; }
        [JsonIgnore]
        public string MetaDataRaw { get; set; } = string.Empty;

        [NotMapped]
        public List<AssetDisposalItemMetaData> MetaData
            => string.IsNullOrEmpty(MetaDataRaw)
                ? []
                : JsonConvert.DeserializeObject<List<AssetDisposalItemMetaData>>(MetaDataRaw);
        [JsonIgnore] public string AppBaseUrl { get; set; } = string.Empty;
        [JsonIgnore] public string ContentRootPath { get; set; } = string.Empty;
    }
}
