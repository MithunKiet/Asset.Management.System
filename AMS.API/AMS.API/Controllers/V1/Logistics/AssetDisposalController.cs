using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Service.IRepository.Logistics;
using AMS.Service.Repository.Logistics;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace AMS.API.Controllers.V1.Logistics
{
    [Route("api/v{version:apiVersion}/logistics/assets/disposal")]
    [RequestSizeLimit(200_000_000)] // optional, increase size limit if needed
    public class AssetDisposalController(IAssetDisposalService assetDisposalService, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment env) : BaseAPIV1Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IWebHostEnvironment _env = env;


        [HttpGet("approval/list")]
        public async Task<IActionResult> FetchDisposalApprovalListAsync([FromQuery] DisposalRequestFilterDto filter)
             => Ok(await assetDisposalService.FetchDisposalApprovalListAsync(filter));

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromForm] DisposalDetailsRequestDto requests)
        {
            requests.AppBaseUrl = $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}";
            requests.ContentRootPath = _env.ContentRootPath;
            return Ok(await assetDisposalService.ExecuteManageDisposalRequestAsync(requests));
        }

        [HttpPost("upload/quotation")]
        public async Task<IActionResult> UploadDisposalQuotationAsync([FromForm] DisposalDetailsRequestDto requests)
        {
            requests.AppBaseUrl = $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}";
            requests.ContentRootPath = _env.ContentRootPath;
            return Ok(await assetDisposalService.SubmitDisposalQuotationAsync(requests));
        }
        [HttpGet("documents/by-request/{requestNumber}")]
        public async Task<IActionResult> FetchDisposalDocumentsByRequestNumberAsync(string requestNumber)
            => Ok(await assetDisposalService.FetchDisposalDocumentsByRequestNumberAsync(requestNumber));

        [HttpGet("documents/quotation/{requestNumber}")]
        public async Task<IActionResult> FetchAssetDisposalQuotationDocumentsAsync(string requestNumber)
            => Ok(await assetDisposalService.FetchAssetDisposalQuotationDocumentsAsync(requestNumber));

        [HttpPost("approval")]
        public async Task<IActionResult> ProcessDisposalApprovalAsync([FromBody] ProcessDisposalApprovalDto requsets)
            => Ok(await assetDisposalService.ProcessDisposalApprovalAsync(requsets));


        [HttpGet("quotation-upload-list")]
        public async Task<IActionResult> GetAssetDisposalForQuotationUploadAsync([FromQuery] DisposalRequestFilterDto filter)
          => Ok(await assetDisposalService.FetchAssetDisposalForQuotationUploadAsync(filter));





        [HttpGet("oascode/approval-list")]
        public async Task<IActionResult> FetchAssetDisposalForOASCodeListAsync([FromQuery] DisposalRequestFilterDto filter)
             => Ok(await assetDisposalService.FetchAssetDisposalForOASCodeListAsync(filter));



        [HttpPost("update-oascode")]
        public async Task<IActionResult> UpdateDisposalOASCodeAsync([FromBody] List<DisposalItemsDataDto> requests)
             => Ok(await assetDisposalService.UpdateDisposalOASCodeAsync(requests));



        [HttpGet("final-disposal/list")]
        public async Task<IActionResult> FetchAssetsReadyForFinalDisposalAsync([FromQuery] DisposalRequestFilterDto filter)
            => Ok(await assetDisposalService.FetchAssetsReadyForFinalDisposalAsync(filter));

        [HttpPost("final-disposal/proceed")]
        public async Task<IActionResult> ProceedToDisposalAsync([FromForm] DisposalDetailsRequestDto requests)
            => Ok(await assetDisposalService.ProceedToDisposalAsync(requests));




        [HttpPost("submit")]
        public async Task<IActionResult> SubmitDisposal([FromForm] DisposalRequestDto request)
        {
            request.AppBaseUrl = $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}/";
            request.ContentRootPath = _env.ContentRootPath;
            return Ok(await assetDisposalService.SaveDisposalAsync(request));
        }


        [HttpPost("{disposalDetailId}/upload-file")]
        public async Task<IActionResult> UploadDisposalDocsAsync([FromForm] IFormFileCollection files, int disposalDetailId)
        {

            var url = _httpContextAccessor.HttpContext.Request.Scheme + "://" + _httpContextAccessor.HttpContext.Request.Host.ToString() + "/";
            return Ok("");
        }






    }
}
