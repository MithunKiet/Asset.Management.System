using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MasterDto
{
    public class UserGroupEmailMappingDto
    {
        public int UserId { get; set; }
        public int UserGroupDirectoryId { get; set; }
        public string MailId { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
    }
}
