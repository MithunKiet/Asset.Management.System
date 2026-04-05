using AMS.Model.Entities.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Accessory
{
    public record AccessoryInventoryHeaderViewDto
    {
        public int Id { get; set; }   
        public int? VendorId { get; set; }  
        public string VendorName { get; set; }   
        public string SAPCode { get; set; }
        public string ContactPerson { get; set; }
        public string ContactNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string DocPath { get; set; }
        public string Remark { get; set; }
        public bool? IsActive { get; set; }  
        public int? DepartmentId { get; set; }  
        public string DepartmentName { get; set; }
        public int? OrganizationId { get; set; }  
        public string Organization { get; set; }
        public int? DisplayOrder { get; set; }  
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }  
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }  
        public bool IsDeleted { get; set; }  
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }  
        public List<AccessoryInventoryDetailViewDto> AccessoryInventoryDetails { get; set; } = [];
    }
}
