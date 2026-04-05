using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Masters
{
    public class UserGroupDirectory
    {
        public int Id { get; set; }
        public string Mailid { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = true;
    }
}
