using AMS.Model.Entities.IdentityTables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public record UserDetailDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int? OrganizationId { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
