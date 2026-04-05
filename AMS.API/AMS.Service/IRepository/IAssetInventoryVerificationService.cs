using AMS.Model.Dto;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;

namespace AMS.Service.IRepository
{
    public interface IAssetInventoryVerificationService
    {
        Task<(PagedList<AssetInventoryApprovalDto> Data, string ReferenceNumber)> GetAssetInventoryApprovalRequestsAsync(AssetInventoryApprovalParams inventoryParams);
        Task<byte[]> ExportAssetInventoryApprovalRequestsAsync(AssetInventoryApprovalParams approvalParams);
        Task<Response<object>> UploadApprovalExcelAsync(Stream fileStream, string yearMonth);
        Task<Response<string>> SubmitAssetInventoryApprovalAsync(string referenceNumber);
        Task<Response<string>> SetAssetInventoryApprovalStatusAsync(AssetInventoryApprovalUpdateRequest updateRequest, CancellationToken cancellationToken = default);
        Task<Response<string>> ProcessAssetInventoryApprovalAsync(ProcessAssetInventoryApprovalRequest request);
        Task<PagedList<AssetInventoryVerificationSummaryDto>> GetAssetInventoryVerificationSummaryAsync(AssetInventoryVerificationFilter inventoryParams);

    }
}
