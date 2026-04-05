using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Response;
using Microsoft.AspNetCore.Http;

namespace AMS.Service.IRepository.Logistics
{
    public interface IAssetTransferService
    {
        Task<Response<List<TransferExestingResultDto>>> ExecuteManageTransferRequestAsync(List<TransferRequestDto> requests);
        Task<Response<List<ViewTransferDetailsDto>>> GetFilteredTransferDetailsAsync(TransferDetailsRequestFilterDto filter);
        Task<Response<List<ViewTransferDetailsDto>>> GetInTransitFilteredTransferDetailsAsync(TransferDetailsRequestFilterDto filter);
        Task<Response<string>> ApproveTransferDetailsAsync(List<int> ids);
        Task<Response<string>> RejectTransferDetailsAsync(List<int> ids);
        Task<Response<List<ViewTransferDetailsDto>>> GetApprovedTransferDetailsAsync(TransferDetailsRequestFilterDto filter);
        Task<Response<string>> UploadTransferDocsAsync(IFormFile file, int transferDetailId, string rootPath, string baseUrl);
        Task<Response<string>> UpdateDispatchDetailsAsync(UpdateDispatchDetailDto request);
        Task<Response<string>> UpdateDispatchDetailsAsync(List<UpdateDispatchDetailDto> request);
        Task<byte[]> ExportTransferAssetDetailsAsync(TransferDetailsRequestFilterDto filter);
        Task<Response<string>> TransferAcceptanceDetailsAsync(List<int> ids);

    }
}
