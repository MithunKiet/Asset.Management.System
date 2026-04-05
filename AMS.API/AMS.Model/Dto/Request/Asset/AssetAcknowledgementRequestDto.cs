using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Asset
{
    public record AssetAcknowledgementRequestDto
    {
        public int UserAssetTransactionId { get; set; }
        public int AssetInventoryId { get; set; }
        public int TargetUserId { get; set; }
        [JsonIgnore] public string CreatedBy { get; set; }

    }
}
