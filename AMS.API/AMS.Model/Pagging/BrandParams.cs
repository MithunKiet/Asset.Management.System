using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class BrandParams : PaginationParams
    {
      
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        

    }
}
