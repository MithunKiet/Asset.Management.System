using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class WarehouseParam: PaginationParams
    {
        public string Code { get; set; } = string.Empty;
        public string  Name  { get; set; } = string.Empty;
        public string  PlantCode  { get; set; } = string.Empty;
        public int  FixSpace { get; set; } 
        public string  Region { get; set; } = string.Empty;
    }
}
