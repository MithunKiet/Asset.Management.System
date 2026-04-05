using AMS.Model.Entities.Logistics.Disposal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Logistics.Amortization
{
    public class AssetAmortizationQuotationDocument
    {
        public long Id { get; set; }
        public long DetailId { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string BaseApiUrl { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public long? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public long? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
