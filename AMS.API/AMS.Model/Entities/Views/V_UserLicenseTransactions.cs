using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views
{
    public class V_UserLicenseTransactions
    {
        public int Id { get; set; }
        public int LicenceInventoryId { get; set; }
        public string TransactionType { get; set; }
        public string OrganizationName { get; set; }
        public string DepartmentName { get; set; }
        public DateTime TransactionTimeStamp { get; set; }
        public string Remark { get; set; }
        public string SystemCode { get; set; }
        public string SAPCode { get; set; }
        public string AdminAssetCode { get; set; }
        public string DepartmentAssetCode { get; set; }
        public string LicenceNumber { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime ExpireDate { get; set; }
        public DateTime InvoiceDate { get; set; }
        public bool IsActive { get; set; }
        public int ReturnDone { get; set; }
        public int IsReturn { get; set; }
        public int LicenceId { get; set; }

    }
}
