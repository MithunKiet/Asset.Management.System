using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public record AppSettingDto
    {
        [JsonIgnore] public int Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public bool Value { get; set; }
        public int  DepartmentId { get; set; }
        public int  OrganizationId { get; set; }
        [JsonIgnore] public int CreatedBy { get; set; }
        [JsonIgnore] public bool IsVisibleOnFrontend { get; set; }
        [JsonIgnore] public bool IsActive { get; set; }



    }
}
