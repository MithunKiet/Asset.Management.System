using AMS.Model.Entities.Masters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Mapping
{
    public class AssetBrandMapping
    {
        public int AssetId { get; set; } // Foreign key referencing AssetMasters
        public int BrandId { get; set; } // Foreign key referencing BrandMasters
    }
}
