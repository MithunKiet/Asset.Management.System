using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.RaiseRequest
{
    public record RaiesRequestUpdateDto
    {
        public int Id { get; set; }
        public int StatusId { get; set; }
        public string Remarks { get; set; }
        public List<RaiesRequestDetailsDto> RaiesRequestDetails { get; set; }
       
    }
}
