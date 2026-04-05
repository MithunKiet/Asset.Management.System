using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.AuthDto
{
    public record LoginResponseDto
    {
        // Identification
        public int Id { get; set; }
        public string UserName { get; set; }


        // Personal Information
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ProfilePicture { get; set; } // URL or Base64 image representation

      
        

        // Activity Tracking
        public DateTime? LastActive { get; set; } // Nullable for cases with no activity recorded

        // Authentication
        public JwtTokenDto JwtToken { get; set; } // JWT token for session authentication
        public List<UserRolesDto> Roles { get; set; } = new(); // List of roles assigned to the user
    }

}
