using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request
{

    public class ReturnRequestDto
    {
        public int UserId { get; set; }
        public List<ReturnedItemDto> ReturnedItems { get; set; }
        public string CreatedBy { get; set; }
    }


}
