using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Asset
{
    public record AssetConfigurationRequestDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Asset Inventory ID is required")]
        public int AssetInventoryId { get; set; }
        public int ProcessorId { get; set; }
        public int RAMId { get; set; }
        public int StorageId { get; set; }
        public bool HasDataCard { get; set; }
        public bool HasLaptopBag { get; set; }
        public bool HasMouse { get; set; }
        public bool HasMonitor { get; set; }
        public bool HasKeyboard { get; set; }
        public bool HasCharger { get; set; }
        public bool HasUPS { get; set; }
        public string Remarks { get; set; }
    }
}
