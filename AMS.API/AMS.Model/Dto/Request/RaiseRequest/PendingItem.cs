using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.RaiseRequest
{
    public sealed class PendingItem
    {
        public string RequestNumber { get; set; } = string.Empty;
        public int AssetAccessoryId { get; set; }
        public string ItemType { get; set; } = string.Empty;
        public string ItemName { get; set; }
        public DateTime RequestDate { get; set; }


    }
}
