using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public class DowntimeOptions
    {
        public string[] ExemptPaths { get; set; } = Array.Empty<string>();
        public string[] BypassRoles { get; set; } = Array.Empty<string>();
        public TimeSpan CacheTtl { get; set; } = TimeSpan.FromSeconds(30);
        public string MaintenancePath { get; set; } = "/maintenance";
    }
}
