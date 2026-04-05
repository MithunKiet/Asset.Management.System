using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Asset
{
    public class AssetProcurementDetailDto
    {
        public int Id { get; set; }
        public int HeaderId { get; set; }
        public int DepartmentId { get; set; }
        public string Remarks { get; set; }
        public decimal UnitRate { get; set; }
        public int PlannedQty { get; set; }
        public int AllocatedQty { get; set; }
        public int BalanceQty { get; set; }
        public decimal Amount { get; set; }
        public string KeyNumber { get; set; }
        public bool IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
