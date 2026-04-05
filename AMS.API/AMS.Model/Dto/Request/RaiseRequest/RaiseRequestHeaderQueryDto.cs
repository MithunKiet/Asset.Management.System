using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.RaiseRequest
{
    public class RaiseRequestHeaderQuery
    {
        public int Top { get; set; } = 0;
        public int DepartmentId { get; set; } = 0;
        public int StatusId { get; set; } = 0;
        public string SearchText { get; set; } = string.Empty;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
