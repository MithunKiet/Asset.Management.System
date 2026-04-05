using AMS.Model.Dto;
using AMS.Model.Dto.Asset;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.Request.Accessories;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.Request.Datacard;
using AMS.Model.Dto.Request.Transfer;
using AMS.Model.Dto.ViewDto.Accessory;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Dto.ViewDto.Asset.AssetAcknowledge;
using AMS.Model.Dto.ViewDto.Datacard;
using AMS.Model.Dto.ViewDto.PurchaseOrderView;
using AMS.Model.Dto.ViewDto.Transaction;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;

namespace AMS.Service.IRepository
{
    public interface ITransactionService
    {
        Task<Response<AssetAllocationRequestDto>> UserAssetAllocationAsync(AssetAllocationRequestDto requestDto);
        Task<Response<object>> UserAccessoryAllocationAsync(AccessoryAllocationRequestDto requestDto);
        Task<Response<AccessoryAllocationDetailsDto>> GetAllocationDetailsAsync(Guid requestId);
        Task<Response<AssetAcknowledgeDetailsResponse>> GetAssetAcknowledgeDetails(int userAssetTransactionId, string serialNumber);
        Task<Response<AssetAcknowledgmentStatusRequestDto>> AssetAcknowledgmentSubmitStatusAsync(AssetAcknowledgmentStatusRequestDto request);
        Task<Response<List<AssetAcknowledgmentStatusRequestDto>>> AssetAcknowledgmentSubmitStatusBulkAsync(List<AssetAcknowledgmentStatusRequestDto> request);
        Task<Response<List<AssetAcknowledgementDto>>> GetAcknowledgedAssetsAsync(AcknowledgedAssetQueryDto queryDto);
        Task<string> GetApproverRoleAsync();
        Task<Response<List<AssetInventoryViewDto>>> GetUserAssetsEligibleForReturnAsync(int userId);
        Task<Response<List<AssetInventoryViewDto>>> GetUserAssetsEligibleForLicenseAsync(int userId);
        Task<Response<List<DatacardViewDto>>> GetUserDatacardEligibleForReturnAsync(int userId);
        Task<Response<List<SoftwareInventoryDto>>> GetUserSoftwareEligibleForReturnAsync(int userId);
        Task<Response<List<LicenceInventoryDto>>> GetUserSoftwareAllocateAsync(int userId);
        Task<Response<List<AccessoryInventoryDetailViewEligibleForReturnDto>>> GetUserAccessoriesEligibleForReturnAsync(int userId);
        Task<Response<ReturnRequestDto>> ReturnUserItemsAsync(ReturnRequestDto requestDto);
        Task<Response<TransferAssetAccessoryDto>> AssetAccessoryTransferAsync(TransferAssetAccessoryDto requestDto);
        Task<Response<List<UserAssetTransactionDto>>> GetHistoryAssetTransactionAsync(int inventoryId);
        Task<Response<DatacardAllocationRequestDto>> UserDatacardAllocationAsync(DatacardAllocationRequestDto requestDto);
        Task<Response<PoAcknowledgeDetailResponse>> GetPoAcknowledgeDetails(string purchaseOrderNumber);
        Task<PagedList<UserAccessoryTransactionViewDto>> RetrievePaginatedAccessoryTransactionsAsync(AccessoryTransactionParams param);
        Task<byte[]> ExportAccessoryTransactionsExcelAsync(AccessoryTransactionParams param);
    }
}
