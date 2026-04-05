using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class AccessoryTransactionParams : PaginationParams
    {
        public string AccessoryName { get; set; }
        public string BrandName { get; set; }
        public string SerialNumber { get; set; }

        public string AssetName { get; set; }
        public string AssetSerialNumber { get; set; }
        public string TransactionType { get; set; }

        public string FullName { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }

        public string OfficialEmail { get; set; }
        public string PersonalPhoneNumber { get; set; }

        public string DepartmentName { get; set; }
        public string BranchName { get; set; }
        public string LocationName { get; set; }

        public string Remarks { get; set; }
        public string TransferRemark { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? TransactionDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

 
    }
}
