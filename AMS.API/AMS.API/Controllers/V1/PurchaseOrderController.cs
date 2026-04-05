using AMS.API.Extensions;
using AMS.Model.Dto;
using AMS.Model.Dto.Request.PurchaseOrder;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PuppeteerSharp;
using PuppeteerSharp.Media;
using System.Security.Claims;
using System.Text;

namespace AMS.API.Controllers.V1
{
    public class PurchaseOrderController(IPurchaseOrderService purchaseOrderService , IWebHostEnvironment hostingEnv, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHost) : BaseAPIV1Controller
    {
        private readonly IPurchaseOrderService _purchaseOrderService  = purchaseOrderService;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IWebHostEnvironment _webHost = webHost;
        private readonly IWebHostEnvironment _hostingEnv = hostingEnv;

        [HttpPost("create-update")]
        public async Task<IActionResult> CreatePurchaseOrderAsync([FromBody] PurchaseOrderReqDto purchaseOrderReqDto)
        {
            return Ok(await _purchaseOrderService.CreatePurchaseOrderAsync(purchaseOrderReqDto, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }


        [HttpGet("paginated")]
        [AllowAnonymous]

        public async Task<IActionResult> RetrievePaginatedPurchaseOrderAsync([FromQuery] PurchaseOrderParams purchaseOrderParams)
        {
            var purchaseOrders = await _purchaseOrderService.RetrievePaginatedPurchaseOrderAsync(purchaseOrderParams);
            Response.AddPaginationHeader(purchaseOrders.CurrentPage, purchaseOrders.PageSize, purchaseOrders.TotalCount, purchaseOrders.TotalPages);
            return Ok(purchaseOrders);
        }


        [HttpGet("purchase-order-type")]
        public async Task<IActionResult> GetOrderTypeAsync()
        {
            return Ok(await _purchaseOrderService.GetOrderTypeAsync());
        }

        [HttpGet("po-details-by-Id")]
        public async Task<IActionResult> GetPODetailsById(int id)
        {
            return Ok(await _purchaseOrderService.GetPODetalsByIdAsync(id));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeletePurchaseOrderAsync([FromQuery] int id)
        {
            return Ok(await _purchaseOrderService.DeletePurchaseOrderAsync(id));
        }

        [HttpGet("{orderId}/purchaseorder-asset-code")]
        public async Task<IActionResult> fatchPurchaseOrderCode(int orderId)
        {
            return Ok(await _purchaseOrderService.fatchPurchaseOrderCodeAsync(orderId, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _purchaseOrderService.ExcelExportAsync();
            var fileName = $"PurchaseOrder{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost("{purchaseorderId}/upload-oas-file")]
        public async Task<IActionResult> UploadOASFile([FromForm] IFormFile file, int purchaseorderId)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            var url = _httpContextAccessor.HttpContext.Request.Scheme + "://" + _httpContextAccessor.HttpContext.Request.Host.ToString() + "/";
            return Ok(await _purchaseOrderService.UploadOASDocsAsync(file, purchaseorderId, _hostingEnv.ContentRootPath, url));
        }


    }
}
