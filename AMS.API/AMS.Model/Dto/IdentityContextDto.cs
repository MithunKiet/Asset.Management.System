using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public record IdentityContextDto
    {
        public int UserId { get; set; } = 0;
        public int OrganizationId { get; set; } = 0;
        public int DepartmentId { get; set; } = 0;
        public int WarehouseId { get; set; } = 0;
        public List<string> Roles { get; set; }
    }
}
