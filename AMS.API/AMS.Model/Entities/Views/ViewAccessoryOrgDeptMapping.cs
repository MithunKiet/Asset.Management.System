using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views
{
    public class ViewAccessoryOrgDeptMapping
    {
        public int Id { get; set; }  // Accessory Id
        public string Name { get; set; }
        public string Code { get; set; }
        public int MappingId { get; set; }
        public int OrganizationId { get; set; }
        public int? DepartmentId { get; set; }
        public bool IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }        
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public bool IsRequestable { get; set; }
    }
}
