using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    /// <summary>
    /// Response DTO for SP_GetAssetConfiguration stored procedure
    /// </summary>
    public class AssetConfigurationResponse
    {
        public AssetConfigurationDetail AssetConfiguration { get; set; }
        public List<AssetAccessoryMapping> AccessoryMappings { get; set; } = [];
    }

    /// <summary>
    /// Result Set 1: Asset Configuration Details
    /// </summary>
    public class AssetConfigurationDetail
    {
        public string Asset { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public int? AssetConfigurationId { get; set; }
        public int? ProcessorId { get; set; }
        public string Processor { get; set; }
        public int? RAMId { get; set; }
        public string RAM { get; set; }
        public int? StorageId { get; set; }
        public string Storage { get; set; }
        public bool HasDataCard { get; set; }
        public bool HasLaptopBag { get; set; }
        public bool HasMouse { get; set; }
        public bool HasMonitor { get; set; }
        public bool HasKeyboard { get; set; }
        public bool HasCharger { get; set; }
        public bool HasUPS { get; set; }
    }

    /// <summary>
    /// Result Set 2: Asset Accessory Mappings
    /// </summary>
    public class AssetAccessoryMapping
    {
        public int AccessoryInventoryDetailId { get; set; }
        public int AssetInventoryId { get; set; }
        public Guid RequestId { get; set; }
        public string AssetSerialNumber { get; set; }
        public string AccessoryCode { get; set; }
        public string AccessoryName { get; set; }
        public string AccessoryBrand { get; set; }
        public string AccessoryModel { get; set; }
        public string AccessorySerialNumber { get; set; }
        public string AccessoryUnit { get; set; }
        public decimal? AccessoryPrice { get; set; }
        public string AccessoryRemark { get; set; }
    }

    /// <summary>
    /// Internal DTO for error handling
    /// </summary>
    public class AssetConfigurationError
    {
        public string ErrorMessage { get; set; }
    }
}
