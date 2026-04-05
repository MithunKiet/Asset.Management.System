using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Dashboard.User
{
    public class UserDashboardDto
    {
        public SummaryDto Summary { get; set; }
        public List<LaptopDto> Laptops { get; set; }
        public List<AccessoryDto> Accessories { get; set; }
        public List<DatacardDto> Datacards { get; set; }
        public List<SoftwareDto> Softwares { get; set; }
        
    }
}
