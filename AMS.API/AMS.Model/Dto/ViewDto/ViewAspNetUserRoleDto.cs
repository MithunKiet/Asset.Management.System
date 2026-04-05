using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    [Keyless]
    public class ViewAspNetUserRoleDto
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string OfficialEmail { get; set; }
        public string UserName { get; set; }
        public int RoleId { get; set; }
        public string Name { get; set; }
        public string NormalizedRoleName { get; set; }
        public int DepartmentId { get; set; }
        public int OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public string DepartmentName { get; set; }
        public string Warehouse { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
