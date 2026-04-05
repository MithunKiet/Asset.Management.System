using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.AuthDto
{
    public record GeneratePasswordDto
    {
        [Required(ErrorMessage = "Username required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "OTP required")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be exactly 6 characters.")]
        public string OTP { get; set; }


        [Required(ErrorMessage = "Password required"), MinLength(6)]
        public string Password { get; set; }

        public string ConfPassword { get; set; }
    }
}
