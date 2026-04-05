using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Logistics.Amortization
{
    public class AssetAmortizationInstallment
    {
        public long Id { get; set; }
        public long DetailId { get; set; }
        public int? UserId { get; set; }
        public int InstallmentNumber { get; set; }
        public DateTime InstallmentDate { get; set; }
        public decimal InstallmentAmount { get; set; }
        public decimal? PaidAmount { get; set; }

        // Computed column:
        public decimal BalanceAmount { get; set; }

        public string Status { get; set; } = string.Empty;
        public DateTime? PaymentDate { get; set; }
        public string Remarks { get; set; }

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
