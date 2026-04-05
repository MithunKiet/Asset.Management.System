using AMS.Model.Dto.Request.InternalPurchaseRequest;
using AMS.Model.Dto.ViewDto.InternalPurchaseRequest;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;

namespace AMS.Service.IRepository
{
    public interface IInternalPurchaseRequestService
    {
        Task<Response<InternalPurchaseRequestReqDto>> CreateUpdateAsync(InternalPurchaseRequestReqDto dto, string userId);

        Task<PagedList<InternalPurchaseRequestViewDto>> RetrievePaginatedAsync(InternalPurchaseRequestParams iprParams);

        Task<Response<InternalPurchaseRequestReqDto>> DeleteAsync(int id, string userId);

        Task<Response<string>> ApproveAsync(int id, string userId);

        Task<Response<string>> RejectAsync(int id, string userId, string? remark);

        Task<Response<List<ApprovalConfigDto>>> GetApprovalConfigAsync();
    }

    public class ApprovalConfigDto
    {
        public int Id { get; set; }
        public int ApprovalLevel { get; set; }
        public int ApproverUserId { get; set; }
        public string? ApproverName { get; set; }
    }
}
