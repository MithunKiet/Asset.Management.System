using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Dashboard.User
{
    public class AccessoryDto
    {
        public string Accessory { get; set; }
        public string SerialNumber { get; set; }
        public DateTime? AssignedDate { get; set; }
        public string Model { get; set; }
    }
}
