using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.RecurringScheduler.Dto
{
    public sealed class ExpiryNotifyRow
    {
        public int SoftwareId { get; set; }
        public int SoftwareModelId { get; set; }
        public string? SoftwareName { get; set; }
        public string SoftwareCode { get; set; } = "";
        public DateTime PurchaseDate { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int VendorId { get; set; }       
        public string? VendorName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string? Cost { get; set; } 


        public int IsAssign { get; set; }
        public string Stage { get; set; } = "";   // D30 / D15 / D1
    }
    public class SoftwareExpiryNotificationLog
    {
        public long Id { get; set; }
        public int SoftwareId { get; set; }
        public DateTime ToDate { get; set; }
        public string Stage { get; set; } = default!;
        public DateTime SentAt { get; set; }
        public string? SentBy { get; set; }
    }
}
