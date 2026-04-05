using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public class UserWarehouseMappingViewDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }

        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }

        public int? RegionId { get; set; }
        public string Region { get; set; }
    }
}
