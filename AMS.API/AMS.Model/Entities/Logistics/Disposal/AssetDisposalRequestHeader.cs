using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Logistics.Disposal
{
    public class AssetDisposalRequestHeader
    {
        public long Id { get; set; }
        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; }
        public int? ApprovalStageId { get; set; }
        public int DepartmentId { get; set; }
        public int OrganizationId { get; set; }
        public int WarehouseId { get; set; }
        public bool IsActive { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public long? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }

        // Navigation property for related documents
        public ICollection<AssetDisposalDocument> Documents { get; set; }
        public ICollection<AssetDisposalQuotationDocument> QuotationDocument { get; set; }
    }

}
