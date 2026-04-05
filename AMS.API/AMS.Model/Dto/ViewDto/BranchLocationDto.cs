using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public record BranchLocationDto
    {
        public int BranchId { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public int LocationId { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
    }
}
