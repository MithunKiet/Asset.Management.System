using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Mapping
{
    public class MenuSubMenuMapping
    {
        public int Id { get; set; }

        [ForeignKey("MenuMaster")]
        public int MenuId { get; set; }
   
        public bool IsParentMenu { get; set; }
        
        public int RoleId { get; set; }
        
        
        [ForeignKey("DepartmentMaster")]
        public int DepartmentId { get; set; }
       
        [ForeignKey("OrganizationMaster")]
        public int OrganizationId { get; set; }

        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; } = 0;
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; } = false;
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
