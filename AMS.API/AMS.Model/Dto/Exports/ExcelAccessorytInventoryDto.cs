using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Exports
{
    public class ExcelAccessorytInventoryDto
    {
        public string Accessory { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string HSNSACCode { get; set; }
        public string VendorName { get; set; }
        public string SAPCode { get; set; }
        public decimal? Price { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string Remark { get; set; }
        public int? TotalQuantity { get; set; }
        public int? UsedQuantity { get; set; }
        public int? DisposedQuantity { get; set; }
        public string DepartmentName { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
