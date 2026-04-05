using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
    public class InstallmentDto
    {
        public int Id { get; set; }
        public int DetailId { get; set; }
        public int UserId { get; set; }
        public int InstallmentNumber { get; set; }
        public DateTime InstallmentDate { get; set; }
        public decimal InstallmentAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public string Status { get; set; }  // Paid / Pending / etc.
        public DateTime? PaymentDate { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
         
    }
}
