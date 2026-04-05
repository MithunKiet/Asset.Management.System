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
    public class DisposalRequestDto
    {
        [JsonIgnore]
        public string MetaDataRaw { get; set; } = string.Empty;

        [NotMapped]
        public List<AssetDisposalItemMetaData> MetaData
            => string.IsNullOrEmpty(MetaDataRaw)
                ? new()
                : JsonConvert.DeserializeObject<List<AssetDisposalItemMetaData>>(MetaDataRaw);

        public string OASCode { get; set; } = string.Empty;
        public IFormFile OASFile { get; set; }
        public IFormFile AcknowledgedFile { get; set; }
        [JsonIgnore] public string AppBaseUrl { get; set; } = string.Empty;
        [JsonIgnore] public string ContentRootPath { get; set; } = string.Empty;
    }

    public class AssetDisposalItemMetaData
    {
        public int Id { get; set; }
        public int AssetInventoryId { get; set; }
        public string Remarks { get; set; }
    }


}

