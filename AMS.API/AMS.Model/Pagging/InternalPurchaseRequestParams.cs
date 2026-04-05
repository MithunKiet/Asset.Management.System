using System;

namespace AMS.Model.Pagging
{
    public class InternalPurchaseRequestParams : PaginationParams
    {
        public string? RequestCode { get; set; }
        public string? Department { get; set; }
        public string? StatusName { get; set; }
        public string? L1ApprovedBy { get; set; }
        public string? L2ApprovedBy { get; set; }
        public string? CreatedBy { get; set; }
    }
}
