using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Settings
{
    public class UserPresenceSettings
    {
        /// <summary>Active within this many seconds → "online", beyond → "idle".</summary>
        public int OnlineThresholdSeconds { get; set; } = 30;

        /// <summary>Active within this many seconds → "idle", beyond → "offline". Also used as the inactivity removal threshold by the background cleanup.</summary>
        public int IdleTimeoutSeconds { get; set; } = 300;

        /// <summary>How frequently (seconds) the background cleanup service runs.</summary>
        public int CleanupIntervalSeconds { get; set; } = 60;
    }
}
