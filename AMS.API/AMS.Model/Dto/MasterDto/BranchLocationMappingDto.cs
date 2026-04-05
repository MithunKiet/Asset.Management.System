using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MasterDto
{
    public record BranchLocationMappingDto
    {
        public int Id { get; set; }                  // Designation Id
        public string Name { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public int? BranchId { get; set; }      // From Mapping Table
        public string BranchName { get; set; }      // From Mapping Table
        public int? LocationId { get; set; }       // From Mapping Table
        public string LocationName { get; set; }       // From Mapping Table
    }
}
