using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.BackgroundJobs
{
    public class ScheduleJobRequest
    {
        public string Minutes { get; set; }
        public string Hours { get; set; }
        public string DayOfMonth { get; set; } = "*";
        public string Month { get; set; } = "*";
        public string DayOfWeek { get; set; }
    }
}
