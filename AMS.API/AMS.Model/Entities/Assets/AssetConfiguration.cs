using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Assets
{
    public class AssetConfiguration
    {
        public int Id { get; set; }
        public int AssetInventoryId { get; set; }
        public int ProcessorId { get; set; }
        public int RAMId { get; set; }
        public int StorageId { get; set; }

        // Default values match SQL defaults
        public bool HasDataCard { get; set; } = false;
        public bool HasLaptopBag { get; set; } = false;
        public bool HasMouse { get; set; } = false;
        public bool HasMonitor { get; set; } = false;
        public bool HasKeyboard { get; set; } = false;
        public bool HasCharger { get; set; } = false;
        public bool HasUPS { get; set; } = false;

        public bool IsActive { get; set; } = true;
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; } = false;
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
