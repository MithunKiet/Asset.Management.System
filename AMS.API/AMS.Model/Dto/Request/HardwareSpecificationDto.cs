using AMS.Model.Enums;
using AMS.Model.Enums.Validator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request
{
    public class HardwareSpecificationDto
    {
        public int Id { get; set; } = 0;

        [ValidEnum(typeof(HardwareSpecificationType))]
        public HardwareSpecificationType ItemType { get; set; }
        public string HardwareSpecifications { get; set; }
        public int? Capacity { get; set; }
        public string Unit { get; set; }
    }

}
