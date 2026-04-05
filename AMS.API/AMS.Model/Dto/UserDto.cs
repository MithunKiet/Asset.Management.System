using AMS.Model.Dto.ViewDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public record UserDto
    {

        public int Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public string Organization { get; set; }
        public string Department { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<AppSettingDto> AppSettings { get; set; }

    }
}
