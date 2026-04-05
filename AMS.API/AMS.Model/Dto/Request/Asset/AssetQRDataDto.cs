using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Asset
{
    public record AssetQRDataDto
    {
        public int Id { get; set; }
        public string AssetName { get; set; }
        public string SerialNumber { get; set; }
        public string DepartmentAssetCode { get; set; }
        public string AdminAssetCode { get; set; }

    }
}
