using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MasterDto
{
    public class UserGroupMappingView
    {
        public int GroupId { get; set; }
        public string Mailid { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public bool IsDeleted { get; set; }
    }
}
