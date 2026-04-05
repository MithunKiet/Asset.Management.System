using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.DatacardDto
{
    public record DataCardDto
    {
        public int Id { get; set; }
        public string ServiceProvider { get; set; }
        public long DatacardNumber { get; set; }
        public string SimNumber { get; set; }
        public string AccountNo { get; set; }
        public int Rental { get; set; }
        public string ConnectionType { get; set; }
        public DateTime DateofIssue { get; set; }
        public DateTime? SuspendedDate { get; set; }
        public int IsActive { get; set; }

        public int ConditionId { get; set; }

    }
}
