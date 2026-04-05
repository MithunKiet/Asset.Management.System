using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views.Asset
{
    public class ViewHardwareSpecification
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal? Value { get; set; }  // decimal(10,2) → maps to nullable decimal
        public string Unit { get; set; }
        public string TypeName { get; set; }      // from LookupType
        public string CategoryName { get; set; }  // from LookupCategory
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
