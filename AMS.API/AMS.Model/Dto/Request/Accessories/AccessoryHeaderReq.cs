using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Accessories
{
    public record AccessoryHeaderReq
    {
        public int Id { get; set; } = 0;
        public int VendorId { get; set; } = 0;
        public string InvoiceNumber { get; set; } = string.Empty;
        public string InvoiceDate { get; set; }
        public string Remark { get; set; } = string.Empty;
        public string DocPath { get; set; }
        public List<AccessoryDetailReq> Details { get; set; } = new List<AccessoryDetailReq>();
        [JsonIgnore] public int CreatedBy { get; set; } = 0;

    }
}
