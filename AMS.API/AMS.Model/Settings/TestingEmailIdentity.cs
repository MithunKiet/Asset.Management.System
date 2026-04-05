using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Settings
{
    public class TestingEmailIdentity
    {
        public string TestToEmail { get; set; } = string.Empty;
        public string TestCcEmails { get; set; } = string.Empty;
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
    }
}
