using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class GatePassFilterDto
    {
        public int AssetId { get; set; } = 10;
        public int DepartmentId { get; set; } = 14;
        public string Gatepassupdate { get; set; } = "NonCreated";
        public string SearchTxt { get; set; }
    }
}
