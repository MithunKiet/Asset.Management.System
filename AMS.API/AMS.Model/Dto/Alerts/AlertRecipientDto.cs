using AMS.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Alerts
{
    public class AlertRecipientDto
    {
        public int Id { get; set; }
        public int OrganizationId { get; set; }
        public int UserId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        // 🔥 Computed property (very useful)
        public string FullName => $"{FirstName} {LastName}";

        public string OfficialEmail { get; set; }
        public string UserName { get; set; }

        public int AlertTypeId { get; set; }

        public string AlertName { get; set; }
        public string AlertCode { get; set; }

        public int RecipientType { get; set; }   // 1=TO, 2=CC, 3=BCC
        public string RecipientTypeName { get; set; }

        public bool AlertIsActive { get; set; }
        public bool IsActive { get; set; }
    }
}
