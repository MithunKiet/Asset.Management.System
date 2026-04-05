using AMS.Model.Entities.Accessories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views.Accessories
{
    public class AccessoryInventoryHeaderView
    {
        public int Id { get; set; }  // Typically required as PK
        public int? VendorId { get; set; }  // Made optional
        public string VendorName { get; set; }  // Strings are nullable by default
        public string SAPCode { get; set; }
        public string ContactPerson { get; set; }
        public string ContactNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string DocPath { get; set; }
        public string Remark { get; set; }
        public bool? IsActive { get; set; }  // Made optional
        public int? DepartmentId { get; set; }  // Made optional
        public string DepartmentName { get; set; }
        public int? OrganizationId { get; set; }  // Made optional
        public string Organization { get; set; }
        public int? DisplayOrder { get; set; }  // Made optional
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }  // Made optional
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }  // Already optional
        public bool IsDeleted { get; set; }  // Made optional
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }  // Already optional
        public List<AccessoryInventoryDetailView> AccessoryInventoryDetails { get; set; } = [];
        
    }
}
