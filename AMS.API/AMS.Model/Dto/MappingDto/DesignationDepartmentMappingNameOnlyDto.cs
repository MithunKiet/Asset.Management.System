using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MappingDto
{
    public record DesignationDepartmentMappingNameOnlyDto
    {
        public string DesignationName { get; set; }
        public string DepartmentName { get; set; }
    }
}
