using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public class RoleMenuMapping_Dto
    {
        public int MenuId { get; set; }
        public int RoleId { get; set; }
        public int DepartmentId { get; set; }
        public int OrganizationId { get; set; }
        public bool IsActive { get; set; }
    }
}
