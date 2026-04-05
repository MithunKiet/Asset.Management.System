using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request
{
    public class LocationCreateDto
    {
        public int BranchId { get; set; }
        public string Location { get; set; }
    }
}
