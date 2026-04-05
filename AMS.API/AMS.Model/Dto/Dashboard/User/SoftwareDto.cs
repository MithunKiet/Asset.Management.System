using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Dashboard.User
{
    public class SoftwareDto
    {
        public string SoftwareName { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? AllocatedDate { get; set; }
    }
}
