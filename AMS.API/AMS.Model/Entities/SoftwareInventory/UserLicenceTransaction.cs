using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.SoftwareInventory
{
    public class UserLicenceTransaction
    {
        public int Id { get; set; }
        public int SoftwareId { get; set; }
        public int TransactionTypeId { get; set; }
        public int? SourceUserId { get; set; } // Nullable
        public int? TargetUserId { get; set; } // Nullable
        public int ProcessedById { get; set; }
        public DateTime TransactionTimeStamp { get; set; } = DateTime.Now; // Default value
        public int? ReturnConditionId { get; set; } // Nullable
        public int Quantity { get; set; }
        public string? Remark { get; set; } // Nullable
        public bool IsActive { get; set; } = true; // Default value
        public bool IsDeleted { get; set; } = false; // Default value
        public DateTime? DeletedDate { get; set; } // Nullable
        public int? DeletedBy { get; set; } // Nullable
        public int? ParentTransactionId { get; set; } // Nullable
        public int OrganizationId { get; set; }
        public int DepartmentId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now; // Default value
        public int? UpdatedBy { get; set; } // Nullable
        public DateTime? UpdatedDate { get; set; } // Nullable
    }
}
