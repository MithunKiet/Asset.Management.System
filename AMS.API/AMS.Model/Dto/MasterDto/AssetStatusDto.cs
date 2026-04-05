using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MasterDto
{
    public record AssetStatusDto
    {
        public int Id { get; set; }
        public string StatusName { get; set; } = string.Empty;
    }
}
