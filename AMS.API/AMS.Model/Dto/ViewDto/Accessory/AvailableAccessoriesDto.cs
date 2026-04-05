using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Accessory
{
    public record AvailableAccessoriesDto
    {
        public int Id { get; set; }
        public string Accessory { get; set; }
        public string SerialNumber { get; set; }
        public int AvailableQuantity { get; set; }

    }
}
