using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public class MenuDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string RouterLink { get; set; }
        public string Icon { get; set; }
        public List<SubMenuDto> subItems { get; set; }

    }

    public class SubMenuDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string RouterLink { get; set; }
        public string Icon { get; set; }
        public int DisplayOrder { get; set; }
    }

}
