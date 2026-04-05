using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
     public class RoleMappingDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string RouterLink { get; set; }
        public string Icon { get; set; }
        public List<RoleMenuMappingDto> subItems { get; set; }
    }

    public class RoleMenuMappingDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string RouterLink { get; set; }
        public string Icon { get; set; }
    }
}
