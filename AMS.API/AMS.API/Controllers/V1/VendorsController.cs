using AMS.API.Extensions;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class VendorsController(IVendorsService vendorService, ILogger<UserController> logger,
        IHttpContextAccessor httpAccessor, IWebHostEnvironment hostingEnv) : BaseAPIV1Controller
    {
        private readonly IVendorsService _vendorService = vendorService;
        private readonly ILogger<UserController> _logger = logger;
        private readonly IHttpContextAccessor _httpAccessor = httpAccessor;
        private readonly IWebHostEnvironment _hostingEnv = hostingEnv;
        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync(VendorMasterReqDto vendor)
        {
            return Ok(await _vendorService.CreateVendorAsync(vendor, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }
        [HttpGet("active-Vendors")]
        public async Task<IActionResult> GetActiveAccessoriesAsync()
        {
            return Ok(await _vendorService.GetActiveVendorsAsync());
        }


        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateVandorStatusAsync([FromQuery] int id)
        {
            return Ok(await _vendorService.UpdateVandorStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAsync([FromQuery] int id)
        {
            return Ok(await _vendorService.DeleteVendorAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedBrandsAsync([FromQuery] VendorMasterParam vendorParams)
        {
            var inventories = await _vendorService.RetrievePaginatedVendorsAsync(vendorParams, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpPost("{vendorId}/upload-file")]
        public async Task<IActionResult> UploadOASFile([FromForm] IFormFile file, int vendorId)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            var url = _httpAccessor.HttpContext.Request.Scheme + "://" + _httpAccessor.HttpContext.Request.Host.ToString() + "/";
            return Ok(await _vendorService.UploadVendorDocsAsync(file, vendorId, _hostingEnv.ContentRootPath, url));
        }


        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync([FromQuery] VendorMasterParam VendorParams)
        {
            var fileContents = await _vendorService.ExcelExportAsync(VendorParams, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var fileName = $"AssetInventory_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }



    }
}
