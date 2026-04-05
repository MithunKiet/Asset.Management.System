using AMS.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.RaiseRequest
{
    public record RequestItemStatusUpdateDto
    {
        public int Id { get; set; }
        public int HeaderId { get; set; }
        public int Status { get; set; }   // Approve, Reject, Complete
        public ItemType ItemType { get; set; }
        public int Quantity { get; set; }
        public string Remark { get; set; }
    }
}
