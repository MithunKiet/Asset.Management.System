using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Accessories
{
    public record AccessoryAllocationRequestDto
    {
        [Required(ErrorMessage = "User is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid User ID.")]
        public int UserId { get; set; }
        public Guid RequestId { get; set; }

        public DateTime? AssignedDate { get; set; }

        [MaxLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
        public string Remarks { get; set; }

        [Required(ErrorMessage = "At least one accessory must be selected.")]
        [MinLength(1, ErrorMessage = "At least one accessory must be selected.")]
        public List<AccessoryMapping> AccessoryMappings { get; set; } = [];

        [JsonIgnore] 
        public string CreatedBy { get; set; }
    }

    public record AccessoryMapping
    {
        [Required(ErrorMessage = "Accessory is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Accessory ID.")]
        public int AccessoryId { get; set; }
        public int? AssetInventoryId { get; set; }
    }
}
