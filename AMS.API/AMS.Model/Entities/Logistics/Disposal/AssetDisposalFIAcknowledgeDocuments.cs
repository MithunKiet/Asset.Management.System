using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Logistics.Disposal
{
   public class AssetDisposalFIAcknowledgeDocument
    {
        public long Id { get; set; }
        [ForeignKey("AssetDisposalRequestHeaders")]
        public long HeaderId { get; set; }
        public AssetDisposalRequestHeader AssetDisposalRequestHeaders { get; set; }
        public string DocumentType { get; set; }
        public string FileName { get; set; }
        public string BaseApiUrl { get; set; }
        public string FilePath { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public long? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
