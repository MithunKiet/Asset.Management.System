using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public class AvailableSoftwareDto
    {
        public int Id { get; set; }
        public string SoftwareModelId { get; set; }
        public string SoftwareName { get; set; }
        public string InvoiceNumber { get; set; }
    }
}
