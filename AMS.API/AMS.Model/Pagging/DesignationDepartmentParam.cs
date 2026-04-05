using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class DesignationDepartmentParam:PaginationParams
    {
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public int Id { get; set; }

    }
}
