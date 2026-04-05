using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Accessories
{
    public record AccessoryDetailReq
    {
        public int Id { get; set; }
        public int AccessoryId { get; set; }
        public int BrandId { get; set; }
        public int ModelId { get; set; }
        public string Description { get; set; }
        public string SerialNumber { get; set; }
        public string HsnCode { get; set; }
        public int Qty { get; set; }
        public string Unit { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
    }
}
