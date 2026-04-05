using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class AccessoryHeaderParam : PaginationParams
    {
        public string VendorName { get; set; }
        public string SAPCode { get; set; }
        public string ContactPerson { get; set; }
        public string ContactNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public string DocPath { get; set; }
        public string Remark { get; set; }
        public string DepartmentName { get; set; }
        public string Organization { get; set; }
        public bool? IsActive { get; set; }

    }

    public class AccessoryDetailExtendedParam : PaginationParams
    {
        public string Accessory { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string HSNSACCode { get; set; }
        public string VendorName { get; set; }
        public string SAPCode { get; set; }
        public string ContactPerson { get; set; }
        public string ContactNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public string DocPath { get; set; }
        public string Remark { get; set; }
        public string DepartmentName { get; set; }
        public string Organization { get; set; }
        public bool? IsActive { get; set; }

    }
}
