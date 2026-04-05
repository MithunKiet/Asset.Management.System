using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
    public class AmortizationInstallmentRequestDto
    {
        public long DetailId { get; set; }
        public DateTime InstallmentDate { get; set; }
        public decimal PaidAmount { get; set; }
        public string Remarks { get; set; }
       
    }
}
