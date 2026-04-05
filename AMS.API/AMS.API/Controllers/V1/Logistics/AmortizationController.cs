using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Service.IRepository;
using AMS.Service.Repository.Logistics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AMS.API.Controllers.V1.Logistics
{
    [Route("api/v{version:apiVersion}/logistics/assets/amortization")]
    [RequestSizeLimit(200_000_000)] // optional, increase size limit if needed
    public class AmortizationController(IAmortizationService amortizationService, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment env) : BaseAPIV1Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IWebHostEnvironment _env = env;


        [HttpPost]
        public async Task<IActionResult> CreateRequestAsync([FromBody] AmortizationRequestDto requests)
            => Ok(await amortizationService.CreateRequestAsync(requests));

        [HttpGet("details")]
        public async Task<IActionResult> GetFilteredAmortizationRequestDetailsAsync([FromQuery] AmortizationDetailsRequestFilterDto filter)
          => Ok(await amortizationService.GetFilteredAmortizationRequestDetailsAsync(filter));

        [HttpGet("details/{detailId:long}")]
        public async Task<IActionResult> GetFilteredAmortizationRequestDetailsAsync(long detailId)
         => Ok(await amortizationService.GetAmortizationDetailsAsync(detailId));

        [HttpGet("approved-details")]
        public async Task<IActionResult> GetApprovedAmortizationDetailsAsync([FromQuery] AmortizationDetailsRequestFilterDto filter)
          => Ok(await amortizationService.GetApprovedAmortizationDetailsAsync(filter));

        [HttpGet("assets/amortization-type")]
        public async Task<IActionResult> GetAmortizedAndDirectPurchaseAssetsAsync([FromQuery] AmortizationDetailsRequestFilterDto filter)
         => Ok(await amortizationService.GetAmortizedAndDirectPurchaseAssetsAsync(filter));
        
        [HttpGet("assets/quotations/uploaded")]
        public async Task<IActionResult> GetAssetsWithUploadedQuotationsAsync([FromQuery] AmortizationDetailsRequestFilterDto filter)
         => Ok(await amortizationService.GetAssetsWithUploadedQuotationsAsync(filter));


        [HttpPost("{amortizationDetailId}/upload-quotation")]
        public async Task<IActionResult> UploadAmortizationDocumentAsync([FromForm] IFormFileCollection files, int amortizationDetailId)
        {
            if (files == null || files.Count == 0)
            {
                return BadRequest("No file uploaded.");
            }
            var url = _httpContextAccessor.HttpContext.Request.Scheme + "://" + _httpContextAccessor.HttpContext.Request.Host.ToString() + "/";
            return Ok(await amortizationService.UploadAmortizationDocumentAsync(files, amortizationDetailId, _env.ContentRootPath, url));
        }


        [HttpPost("purchase-order/submit")]
        public async Task<IActionResult> SubmitAmortizationPurchaseOrderAsync([FromForm] AmortizationDetailsRequestDto requests)
        {
            requests.AppBaseUrl = $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}";
            requests.ContentRootPath = _env.ContentRootPath;
            return Ok(await amortizationService.SubmitAmortizationPurchaseOrderAsync(requests));
        }


        [HttpDelete("quatation-documents")]
        public async Task<IActionResult> DeleteAmortizationQuatationDocumentsAsync(long detailId)
            => Ok(await amortizationService.DeleteAmortizationQuatationDocumentsAsync(detailId));


        [HttpPost("approve")]
        public async Task<IActionResult> ApproveAmortizationAsync([FromBody] List<AmortizationApprovalDto> ids)
            => Ok(await amortizationService.ApproveAmortizationAsync(ids));

        [HttpPost("reject")]
        public async Task<IActionResult> RejectAmortizationAsync([FromBody] List<int> ids)
            => Ok(await amortizationService.RejectAmortizationAsync(ids));

        [HttpPost("installments")]
        public async Task<IActionResult> ManageAssetAmortizationInstallmentAsync([FromBody] AmortizationInstallmentRequestDto request)
            => Ok(await amortizationService.ManageAssetAmortizationInstallmentAsync(request));

    }
}
