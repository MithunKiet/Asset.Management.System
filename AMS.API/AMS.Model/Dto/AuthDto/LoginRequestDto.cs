using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.AuthDto
{
    [DebuggerDisplay("Username = {Username}, IsRemember = {IsRemember}")]
    public record LoginRequestDto
    {
        [Required(ErrorMessage = "Username required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(16, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 16 characters long")]
        public string Password { get; set; }
        public bool IsRemember { get; set; }
    }
}
