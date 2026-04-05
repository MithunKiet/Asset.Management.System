using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public record AssetDto
    {
        public int Id { get; set; } // e.g., 1
        public string Name { get; set; } // e.g., "ATS Switch"
        public string Code { get; set; } // e.g., "ATS"
        public string AssetCodePrefix { get; set; }

        public int TypeId { get; set; } // e.g., 1
        public string Type { get; set; } // e.g., 1
        public int CategoryId { get; set; } // e.g., 2
        public int AssetCategoryId { get; set; }

        public string CategoryCode { get; set; } // e.g., "CH&CS"
        public string CategoryName { get; set; } // e.g., "Computer Hardware and Capitalized Software"
        public int OrganizationId { get; set; } // e.g., 1
        public int DepartmentId { get; set; } // e.g., 1
        public string DepartmentCode { get; set; } // e.g., NULL (optional field)
        public string DepartmentName { get; set; } // e.g., NULL (optional field)
        public bool IsActive { get; set; } // e.g., 1 (converted to boolean for clarity)
        public int DisplayOrder { get; set; } // e.g., 1

        [JsonIgnore] public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

    }
}
