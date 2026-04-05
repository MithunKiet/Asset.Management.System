using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Asset
{
    public record AssetAcknowledgmentStatusRequestDto
    {
        public int UserAssetTransactionId { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public int TargetUserId { get; set; }
        [MaxLength(500)]
        public string Remarks { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

}
