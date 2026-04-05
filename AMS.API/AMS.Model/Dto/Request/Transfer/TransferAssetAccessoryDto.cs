using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Transfer
{
    public record TransferAssetAccessoryDto
    {
        public int FromUserId { get; set; }
        public int ToUserId { get; set; }
        public DateTime TransferDate { get; set; }
        public string TransferRemark { get; set; }
        public List<SelectedAssetAccessoryDto> SelectedAssetAccessories { get; set; }
        public List<SelectedDatacardDto> selectedDatacard { get; set; }
        public List<SelectedSoftwareDto> selectedSoftware { get; set; }
        [JsonIgnore] public string CreatedBy { get; set; }

    }
}
