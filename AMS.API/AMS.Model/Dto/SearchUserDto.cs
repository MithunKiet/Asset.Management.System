using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public record SearchUserDto
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; }
        public string WorkdayId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
        public string Branch { get; set; }
        public string Location { get; set; }
        public string Designation { get; set; }
    }

}
