using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Asset
{
    public record ViewHardwareSpecificationDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal? Value { get; set; }  // decimal(10,2) → maps to nullable decimal
        public string Unit { get; set; }
        public string TypeName { get; set; }      // from LookupType
        public string CategoryName { get; set; }  // from LookupCategory
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
