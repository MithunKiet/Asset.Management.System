using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request
{

    public class VendorMasterReqDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(255, ErrorMessage = "Name cannot exceed 255 characters.")]
        public string Name { get; set; }

        [StringLength(255, ErrorMessage = "SAPCode cannot exceed 255 characters.")]
        public string SAPCode { get; set; }

        public int? StateId { get; set; }

        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
        public string Address { get; set; }

        [StringLength(10, MinimumLength = 10, ErrorMessage = "PAN must be exactly 10 characters.")]
        [RegularExpression(@"^[a-zA-Z]{5}[0-9]{4}[a-zA-Z]$", ErrorMessage = "PAN must be in the format AAAAA1234A.")]
        public string PAN { get; set; }

        [StringLength(15, MinimumLength = 15, ErrorMessage = "GSTNumber must be exactly 15 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9]{15}$", ErrorMessage = "GSTNumber must be exactly 15 alphanumeric characters.")]
        public string GSTNumber { get; set; }

        [StringLength(255, ErrorMessage = "ContactPerson cannot exceed 255 characters.")]
        public string ContactPerson { get; set; }

        [StringLength(20, ErrorMessage = "ContactNumber cannot exceed 20 characters.")]
        public string ContactNumber { get; set; }

        [StringLength(255, ErrorMessage = "EmailId cannot exceed 255 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string EmailId { get; set; }
        public bool IsMSME { get; set; } = false;        
        public bool IsAgreement { get; set; } = false;
        public DateTime? AgreementStartDate { get; set; }
        public DateTime? AgreementEndDate { get; set; }
       
        [JsonIgnore]
        public int? CreatedBy { get; set; }
    }
}
