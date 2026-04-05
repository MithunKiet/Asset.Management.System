using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Assets
{
    public class AssetInventoryImport
    {
        public string SAPCode { get; set; }
        public string AdminAssetCode { get; set; }
        public string ITAssetsCode { get; set; }
        public string AssetsStatus { get; set; }
        public string AssetName { get; set; }
        public string Branch { get; set; }
        public string Location { get; set; }
        public string Department { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public string SerialNo { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? OriginalValue { get; set; }
        public string Warranty { get; set; }
        public string PONo { get; set; }
        public string AssetCondition { get; set; }
        public string Remark { get; set; }
        public int OrganizationId { get; set; }
        public int DepartmentId { get; set; }
        public int CreatedBy { get; set; }
    }
}
