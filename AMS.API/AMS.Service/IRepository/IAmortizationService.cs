using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Entities.Logistics.Amortization;
using AMS.Model.Response;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IAmortizationService
    {
        Task<Response<List<AmortizationExistingResultDto>>> CreateRequestAsync(AmortizationRequestDto requests);
        Task<Response<List<AssetAmortizationRequestDetailView>>> GetFilteredAmortizationRequestDetailsAsync(AmortizationDetailsRequestFilterDto filter);
        Task<Response<List<AssetAmortizationRequestDetailView>>> GetAmortizationDetailsAsync(long detailId);
        Task<Response<List<AssetAmortizationRequestDetailView>>> GetApprovedAmortizationDetailsAsync(AmortizationDetailsRequestFilterDto filter);
        Task<Response<List<AssetAmortizationRequestDetailView>>> GetAmortizedAndDirectPurchaseAssetsAsync(AmortizationDetailsRequestFilterDto filter);
        Task<Response<List<AssetAmortizationRequestDetailView>>> GetAssetsWithUploadedQuotationsAsync(AmortizationDetailsRequestFilterDto filter);
        Task<Response<bool>> UploadAmortizationDocumentAsync(IFormFileCollection files, int amortizationDetailId, string rootPath, string baseUrl);
        Task<Response<string>> SubmitAmortizationPurchaseOrderAsync(AmortizationDetailsRequestDto requests);
        Task<Response<bool>> DeleteAmortizationQuatationDocumentsAsync(long detailId);
        Task<Response<string>> ApproveAmortizationAsync(List<AmortizationApprovalDto> ids);
        Task<Response<string>> RejectAmortizationAsync(List<int> ids);
        Task<Response<string>> ManageAssetAmortizationInstallmentAsync(AmortizationInstallmentRequestDto request);
    }
}
