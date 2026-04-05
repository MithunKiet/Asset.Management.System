using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Accessory
{
    public record AccessoryReplacementCycleDto
    {
        public int UserId { get; set; }
        public int AccessoryId { get; set; }
        public string AccessoryName { get; set; } = string.Empty;
        public decimal ReplacementCycleInYears { get; set; }
        public DateTime AllocatedDate { get; set; }
        public DateTime NextEligibleDate { get; set; }
    }
}
