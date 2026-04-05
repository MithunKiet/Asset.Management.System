using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Masters
{
    public class VendorMaster
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SAPCode { get; set; }
        public int? StateId { get; set; }
        public string Address { get; set; }
        public string PAN { get; set; }
        public string GSTNumber { get; set; }
        public string ContactPerson { get; set; }
        public string ContactNumber { get; set; }
        public string EmailId { get; set; }
        public bool IsMSME { get; set; } = false;          
        public bool IsAgreement { get; set; } = false;    
        public DateTime? AgreementEndDate { get; set; }
        public DateTime? AgreementStartDate { get; set; }
        public string DocPath { get; set; }

        public int DisplayOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
