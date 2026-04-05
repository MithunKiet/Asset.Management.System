using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MasterDto
{
   public class UserRoleDto
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }

    }

    public class RoleDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }
}
