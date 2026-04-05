using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MasterDto
{
    public class AccessoryMasterRequestableDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsRequestable { get; set; }
        public int AvailableStockQuantity { get; set; }
        public bool HasAvailableStockFlag { get; set; }
        public int OrganizationId { get; set; }

    }
}
