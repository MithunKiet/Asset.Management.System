using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MappingDto
{
    public class DesignationDepartmentRequestDto
    {
        public int DesignationId { get; set; }
        public int DepartmentId { get; set; }
        public string DesignationName { get; set; }
        public string DepartmentName { get; set; }
    }
}
