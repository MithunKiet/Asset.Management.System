using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Asset
{
    public record AssetAllocationRequestDto
    {
        private string _previousSerialNumber;

        public int Id { get; set; }

        [Required(ErrorMessage = "Asset is required.")]
        public int AssetId { get; set; }

        [Required(ErrorMessage = "User is required.")]
        public int UserId { get; set; }
        public DateTime AssignedDate { get; set; }
        public int IsDataCardEligible { get; set; }
        public string PreviousSerialNumber
        {
            get => _previousSerialNumber;
            set => _previousSerialNumber = value?.Trim();
        }
        public int JustificationCriteriaId { get; set; }
        public int AssetAgeId { get; set; }
        public string Remarks { get; set; }
        public bool HasAcknowledgement { get; set; }
        public List<int> AccessoriesIds { get; set; } = [];
        public List<int> SoftwareIds { get; set; } = [];
        [JsonIgnore] public string CreatedBy { get; set; }
        [JsonIgnore] public string Referer { get; set; }
      

    }
}
