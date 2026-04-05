using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class VendorMasterParam : PaginationParams
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string SAPCode { get; set; }
        public string StateName { get; set; }
        public string Address { get; set; }
        public string PAN { get; set; }
        public string GSTNumber { get; set; }
        public string ContactPerson { get; set; }
        public string ContactNumber { get; set; }
        public string EmailId { get; set; }

    }
}
