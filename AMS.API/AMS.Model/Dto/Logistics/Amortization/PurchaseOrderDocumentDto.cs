using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
    public class PurchaseOrderDocumentDto
    {
        public long Id { get; set; }
        public long DetailId { get; set; }
        public string DocumentType { get; set; }
        public string FileName { get; set; }
        public string BaseApiUrl { get; set; }
        public string FilePath { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
    }
}
