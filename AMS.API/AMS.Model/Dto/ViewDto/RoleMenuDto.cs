using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public record RoleMenuDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string RouterLink { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime? CreatedDate { get; set; }

        public List<RoleSubMenuDto> SubMenus { get; set; } = new();

    }
}
