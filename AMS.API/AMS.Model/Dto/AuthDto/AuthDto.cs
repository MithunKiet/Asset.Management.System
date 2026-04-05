using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.AuthDto
{
    public record AuthDto
    {
            public string AuthToken { get; set; }
            public string RefreshToken { get; set; }
            public DateTime ExpiresIn { get; set; }
    }
}
