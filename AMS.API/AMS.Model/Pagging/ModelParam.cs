using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class ModelParam : PaginationParams
    {
        public string Model { get; set; } = string.Empty;
        public string Asset { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
    }
}
