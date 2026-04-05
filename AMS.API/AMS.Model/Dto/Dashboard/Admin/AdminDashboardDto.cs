using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Dashboard.Admin
{
    public class AdminDashboardDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int OrgansationId { get; set; }
        public int DepartmentId { get; set; }
        public int TotalStockAll { get; set; }
        public int TotalStock { get; set; }
        public int TotalAccessoriesAll { get; set; }
        public int AllocatedStockAll { get; set; }
        public int AllocatedStock { get; set; }
        public int InStockAll { get; set; }
        public int InStock { get; set; }
        public int NewStockChart { get; set; }


        public int TotalSoftwareAll { get; set; }
        public int TotalSoftware { get; set; }
        public int InUseSoftwareAll { get; set; }
        public int InUseSoftware { get; set; }
        public int ExpirSoftwareAll { get; set; }
        public int ExpirSoftware { get; set; }

        public int TotalUserAll { get; set; }
        public int TotalUser { get; set; }

        public int CurrentMonthNewStock { get; set; }
        public int LastMonthNewStock { get; set; }

        public int InStockChart { get; set; }
        public int InUseChart { get; set; }
        public int DisposeChart { get; set; }

    }
}
