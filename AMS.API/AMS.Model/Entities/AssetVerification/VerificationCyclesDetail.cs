using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.AssetVerification
{
    public class VerificationCyclesDetail
    {
        public int Id { get; set; }
        public int VerificationCycleId { get; set; }
        public int SBUUserId { get; set; }
        public int BCMUserId { get; set; }
        public int BMUserId { get; set; }
        public int BranchId { get; set; }
        public int? RegionId { get; set; }
        public int? LocationId { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
