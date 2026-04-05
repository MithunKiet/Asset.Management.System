using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public class TransactionTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        //public string SoftwareCode { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;
        [JsonIgnore] public bool IsActive { get; set; } = true;
        [JsonIgnore] public int DisplayOrder { get; set; } = 0;
        [JsonIgnore] public int? CreatedBy { get; set; }
    }
}
