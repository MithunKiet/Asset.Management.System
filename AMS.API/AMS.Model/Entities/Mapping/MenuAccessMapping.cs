using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Mapping
{

    public sealed class MenuAccessMapping
    {
        // Mapping tuple
        public int MenuId { get; set; }
        public int RoleId { get; set; }
        public int DepartmentId { get; set; }
        public int OrganizationId { get; set; }

        // Presentation / flags
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        // Audit
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }


    }
}
