using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Masters
{
    public class ModelMaster
    {
        public int Id { get; set; }
        public string Model { get; set; } = string.Empty;
        [ForeignKey("AssetMaster")]
        public int AssetId { get; set; }
        [ForeignKey("BrandMaster")]
        public int BrandId { get; set; }
        public int IsAccessoryModel { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; } = 0;
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; } = false;
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
