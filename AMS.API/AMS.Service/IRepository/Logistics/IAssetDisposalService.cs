using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository.Logistics
{
    public interface IAssetDisposalService
    {
        #region for BLM
        Task<Response<List<DisposalRequestResultDto>>> ExecuteManageDisposalRequestAsync(DisposalDetailsRequestDto requests);
        Task<Response<List<AssetDisposalDocumentDto>>> FetchDisposalDocumentsByRequestNumberAsync(string requestNumber);
        Task<Response<List<ViewAssetDisposalDetailsDto>>> FetchAssetDisposalForQuotationUploadAsync(DisposalRequestFilterDto filter);
        Task<Response<List<AssetDisposalDocumentDto>>> FetchAssetDisposalQuotationDocumentsAsync(string requestNumber);
        Task<Response<List<ViewAssetDisposalDetailsDto>>> FetchAssetsReadyForFinalDisposalAsync(DisposalRequestFilterDto filter);
        Task<Response<string>> SubmitDisposalQuotationAsync(DisposalDetailsRequestDto requests);
        Task<Response<string>> ProceedToDisposalAsync(DisposalDetailsRequestDto requests);
        #endregion
         

        #region for HO Admin
        Task<Response<List<ViewAssetDisposalDetailsDto>>> FetchDisposalApprovalListAsync(DisposalRequestFilterDto filter);
        Task<Response<List<ViewAssetDisposalDetailsDto>>> FetchAssetDisposalForOASCodeListAsync(DisposalRequestFilterDto filter);
        Task<Response<string>> ProcessDisposalApprovalAsync(ProcessDisposalApprovalDto requsets);
        Task<Response<string>> UpdateDisposalOASCodeAsync(List<DisposalItemsDataDto> requests);
        #endregion








        Task<Response<string>> SaveDisposalAsync(DisposalRequestDto filter);


    }
}
