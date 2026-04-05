using AMS.Model.Dto.Request.Transfer;
using System;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public class LicenseInventoriesTransactionDto
    {
        [Required(ErrorMessage = "Asset is required.")]
        public int SoftwareId { get; set; }
        public string SoftwareName { get; set; }

        [Required(ErrorMessage = "User is required.")]
        public int UserId { get; set; }
        public DateTime AssignedDate { get; set; }
        public string Remarks { get; set; }
        public string Account { get; set; }
        public List<SelectedAssetAccessoryDto> SelectedAssetAccessories { get; set; }
        [JsonIgnore] public string CreatedBy { get; set; }
    }
}
