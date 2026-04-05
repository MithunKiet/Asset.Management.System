using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MasterDto
{
    public record DesignationDepartmentMappingDto
    {
        public int Id { get; set; }                  // Designation Id
        public string Name { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public int? DesignationId { get; set; }      // From Mapping Table
        public string DesignationName { get; set; }      // From Mapping Table
        public int? DepartmentId { get; set; }       // From Mapping Table
        public string DepartmentName { get; set; }       // From Mapping Table
    }

}
