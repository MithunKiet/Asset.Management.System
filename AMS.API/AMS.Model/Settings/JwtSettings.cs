using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Settings
{
    public record JwtSettings
    {
        public string Secret { get; set; }              // Secret key for signing tokens
        public string[] ValidIssuers { get; set; }      // List of valid token issuers
        public string[] ValidAudiences { get; set; }    // List of valid token audiences
        public int TokenValidityInMinutes { get; set; } // Token expiration in minutes
        public int RefreshTokenValidityInDays { get; set; } // Refresh token expiration in days
    }
}
