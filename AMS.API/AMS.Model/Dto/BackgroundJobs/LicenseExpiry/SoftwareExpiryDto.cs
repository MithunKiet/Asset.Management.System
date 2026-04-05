using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.BackgroundJobs.LicenseExpiry
{
    public record SoftwareExpiryDto
    {
        public int SoftwareId { get; set; }

        public string SoftwareName { get; set; }
        public string SoftwareCode { get; set; }

        public DateTime PurchaseDate { get; set; }
        public DateTime InvoiceDate { get; set; }

        public string VendorName { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public string Cost { get; set; }

        public int IsAssign { get; set; }  // 1 = Yes, 0 = No

        public string Stage { get; set; }  // D-30, D-15, 0, +1 etc.
    }
}
