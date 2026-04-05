using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class GatePassApprovals
    {
        [Key]
        public int Id { get; set; }
        public int GatePassId { get; set; }
        public string LevelName { get; set; }
        public int ApprovalLevelId { get; set; }
        public int ApproverUserId { get; set; }
        public string ApproverName { get; set; }

        public string Status { get; set; }
        public string Remark { get; set; }
        public DateTime? ActionDate { get; set; }
    }
}
