using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Dashboard.User
{
    public class DatacardDto
    {
        public string DatacardNumber { get; set; }
        public string SimNumber { get; set; }
        public DateTime? DateOfIssue { get; set; }
        public string ConnectionType { get; set; }
    }
}
