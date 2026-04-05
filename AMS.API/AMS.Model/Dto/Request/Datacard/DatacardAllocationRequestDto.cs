using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Datacard
{
    public record DatacardAllocationRequestDto
    {
        [Required(ErrorMessage = "Asset is required.")]
        public int DatacardId { get; set; }

        [Required(ErrorMessage = "User is required.")]
        public int UserId { get; set; }
        public DateTime AssignedDate { get; set; }
        public string Remarks { get; set; }
        public string Account { get; set; }
        [JsonIgnore] public string CreatedBy { get; set; }
    }
}
