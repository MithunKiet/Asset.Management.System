using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Asset
{
    public class MapDepartmentRequest
    {
        public int UserId { get; set; }
        public List<int> DepartmentIds { get; set; }
    }
}
