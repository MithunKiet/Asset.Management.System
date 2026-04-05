using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public class MailRequest
    {
        // 1. Sender
        public string From { get; set; }

        // 2. Recipients
        public List<string> ToEmails { get; set; } = new();
        public List<string> CCEmails { get; set; } = new();

        // 3. Content
        public string Subject { get; set; }
        public string Body { get; set; }

        // 4. Metadata / Context
        public int OrganizationId { get; set; }
    }


}
