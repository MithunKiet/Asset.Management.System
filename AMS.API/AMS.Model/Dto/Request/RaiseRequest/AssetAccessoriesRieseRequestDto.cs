using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AMS.Model.Dto.Request.RaiseRequest
{
    public record AssetAccessoriesRieseRequestDto
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
     }
}
