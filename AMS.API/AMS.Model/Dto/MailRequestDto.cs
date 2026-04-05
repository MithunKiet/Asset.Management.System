using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public record MailRequestDto
    {
        public string FromEmail { get; set; }
        public string ToEmail { get; set; }
        public string CcEmails { get; set; }
        //public string Name { get; set; }
        public string Subject { get; set; }
        public string BodyHtml { get; set; }
    }
}
