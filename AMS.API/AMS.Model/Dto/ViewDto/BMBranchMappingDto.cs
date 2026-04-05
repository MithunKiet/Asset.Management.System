using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public class BMBranchMappingDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int StateId { get; set; }

        public string State { get; set; }

        public string Code { get; set; }

        public int RegionId { get; set; }

        public string Region { get; set; }

        public bool IsActive { get; set; }

        public bool IsMapped { get; set; }
    }
}
