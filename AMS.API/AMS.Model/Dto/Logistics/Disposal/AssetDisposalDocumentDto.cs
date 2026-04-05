using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AMS.Model.Dto.Logistics.Disposal
{
    public record AssetDisposalDocumentDto
    {
        public long Id { get; set; }
        public long HeaderId { get; set; }
        public string RequestNumber { get; set; }
        public string FileName { get; set; }
        public string DocumentType { get; set; }
        public string BaseApiUrl { get; set; }
        public string FilePath { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}
