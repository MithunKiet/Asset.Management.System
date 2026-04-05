using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Mapping
{
    public class OrganizationAssetMapping
    {
        public int AssetMasterId { get; set; }
        public int OrganizationId { get; set; }
        public int DepartmentId  { get; set; }
    }
}
