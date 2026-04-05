using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.SignalR
{
    public class ActiveUserDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public DateTime LastActivityTime { get; set; }
        public string Status { get; set; }
        public int ConnectionCount { get; set; }
    }
}
