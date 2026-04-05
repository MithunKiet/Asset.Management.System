using AMS.API.Extensions;
using AMS.Model.Dto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AMS.API.Controllers.V1
{
    public class LicenseInventoryController(ILicenseInventoryService licenseInventoryService, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHost) : BaseAPIV1Controller
    {
        private readonly ILicenseInventoryService _licenseInventoryService = licenseInventoryService;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IWebHostEnvironment _webHost = webHost;



        [HttpPost("create-update")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateLicenseInventoryAsync([FromForm] LicenceInventoryDto form)
        {
            if (string.IsNullOrWhiteSpace(form.MetadataJson))
                return BadRequest("metadataJson is required.");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            };
            // Optional: treat "" as null for common types
            options.Converters.Add(new EmptyStringToNullConverterFactory());

            var dto = JsonSerializer.Deserialize<LicenceInventoryDto>(form.MetadataJson, options);

            if (dto is null)
                return BadRequest("Invalid metadataJson.");

            if (form.FileImport is not null && form.FileImport.Length > 0)
            {
                var webRoot = _webHost.WebRootPath;
                if (string.IsNullOrWhiteSpace(webRoot))
                {
                    webRoot = Path.Combine(_webHost.ContentRootPath, "wwwroot");
                }
                var uploadsRoot = Path.Combine(webRoot, "uploads", "software");
                Directory.CreateDirectory(uploadsRoot);

                var originalName = Path.GetFileName(form.FileImport.FileName);
                var ext = Path.GetExtension(originalName);
                var storedName = $"{Guid.NewGuid():N}{ext}";
                var savePath = Path.Combine(uploadsRoot, storedName);

                using (var stream = System.IO.File.Create(savePath))
                {
                    await form.FileImport.CopyToAsync(stream);
                }

                dto.DocPath = $"/uploads/software/{storedName}";
                dto.FileOriginalName = originalName;
                dto.FileStoredName = storedName;
                dto.FileSizeBytes = form.FileImport.Length;
                dto.FileContentType = form.FileImport.ContentType;
            }
            return Ok(await _licenseInventoryService.CreateLicenseInventoryAsync(dto, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        public sealed class EmptyStringToNullConverterFactory : JsonConverterFactory
        {
            public override bool CanConvert(Type typeToConvert)
                => Nullable.GetUnderlyingType(typeToConvert) is Type u &&
                   (u == typeof(int) || u == typeof(long) || u == typeof(decimal) || u == typeof(DateTime));

            public override JsonConverter CreateConverter(Type type, JsonSerializerOptions options)
            {
                var underlying = Nullable.GetUnderlyingType(type)!;
                return (JsonConverter)Activator.CreateInstance(typeof(EmptyStringToNullConverter<>).MakeGenericType(underlying))!;
            }

            private sealed class EmptyStringToNullConverter<T> : JsonConverter<T?> where T : struct
            {
                public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                {
                    if (reader.TokenType == JsonTokenType.String)
                    {
                        var s = reader.GetString();
                        if (string.IsNullOrWhiteSpace(s)) return null;
                        if (typeof(T) == typeof(DateTime) && DateTime.TryParse(s, out var dt))
                            return (T?)(object)dt;
                        try
                        {
                            return (T?)Convert.ChangeType(s, typeof(T), System.Globalization.CultureInfo.InvariantCulture);
                        }
                        catch { return null; }
                    }
                    if (reader.TokenType == JsonTokenType.Null) return null;
                    return JsonSerializer.Deserialize<T>(ref reader, options);
                }
                public override void Write(Utf8JsonWriter writer, T? value, JsonSerializerOptions options)
                {
                    if (value.HasValue) JsonSerializer.Serialize(writer, value.Value, options);
                    else writer.WriteNullValue();
                }
            }
        }


        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedLicenseInventoriesAsync( [FromQuery] SoftwareInventoriesParams inventoriesParams)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var users = await _licenseInventoryService
                .RetrievePaginatedLicenseInventoriesAsync(inventoriesParams, userId);

            // Build origin dynamically from the current request (e.g., https://localhost:7062)
            var origin = $"{Request.Scheme}://{Request.Host.Value}";

            // Rewrite DocPath for each record
            foreach (var item in users) // or just `foreach (var item in users)` depending on your PagedList
            {
                if (!string.IsNullOrWhiteSpace(item.DocPath))
                {
                    // If it's already absolute, leave it alone
                    if (!Uri.IsWellFormedUriString(item.DocPath, UriKind.Absolute))
                    {
                        var clean = item.DocPath.StartsWith("/") ? item.DocPath : "/" + item.DocPath;
                        item.DocPath = $"{origin}{clean}";
                    }
                }
            }
            Response.AddPaginationHeader(users.CurrentPage, users.PageSize, users.TotalCount, users.TotalPages);
            return Ok(users);
            
        }



        [HttpPost("create-licence-update")]
        public async Task<IActionResult> CreateLicenseMasterAsync(SoftwareMasterDto licenceMasterDto)
        {
            return Ok(await _licenseInventoryService.CreateLicenseMasterAsync(licenceMasterDto, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("software-master")]
        public async Task<IActionResult> GetLicenseMasterAsync()
        {
            return Ok(await _licenseInventoryService.GetLicenseMasterAsync());
        }

        [HttpGet("{softwareId}/department-licence-code")]
        public async Task<IActionResult> FatchDepartmentLicenseCodeAsync(int softwareId)
        {
            return Ok(await _licenseInventoryService.FatchDepartmentLicenseCodeAsync(softwareId, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync([FromQuery] SoftwareInventoriesParams softwareParams)
        {
            var fileContents = await _licenseInventoryService.ExcelExportAsync(softwareParams, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var fileName = $"LicenseInventory_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost("{Id}/upload-si-file")]
        public async Task<IActionResult> UploadOASFile([FromForm] IFormFile file, int swInventoryId)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            var url = _httpContextAccessor.HttpContext.Request.Scheme + "://" + _httpContextAccessor.HttpContext.Request.Host.ToString() + "/";
            return Ok(await _licenseInventoryService.UploadswInvetDocsAsync(file, swInventoryId, _webHost.ContentRootPath, url));
        }

        [HttpGet("{Id}/license-by-id")]
        public async Task<IActionResult> GetLicenseInventoryByIdAsync(int Id)
        {
            var result = await _licenseInventoryService.GetLicenseInventoryByIdAsync(Id);
            return Ok(result);
        }

        [HttpPost("license-allocation")]
        public async Task<IActionResult> LicenseAllocationAsync([FromBody] LicenseInventoriesTransactionDto licenseInventoriesTransactionDto)
        {
            return Ok(await _licenseInventoryService.AllocateLicenseAsync(licenseInventoriesTransactionDto, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("transaction-type")]
        public async Task<IActionResult> GetTransactionTypeAsync()
        {
            return Ok(await _licenseInventoryService.GetTransactionTypeAsync());
        }

        [HttpGet("license-type")]
        public async Task<IActionResult> GetLicenseTypeAsync()
        {
            return Ok(await _licenseInventoryService.GetLicenseTypeAsync());
        }

        [HttpGet("paginated-user-license-transaction")]
        public async Task<IActionResult> RetrievePaginatedUserLicenseTransactionAsync([FromQuery] SoftwareInventoriesParams inventoriesParams)
        {
            var usersLicenseTransaction = await _licenseInventoryService.RetrievePaginatedUserLicenseTransactionAsync(inventoriesParams);
            Response.AddPaginationHeader(usersLicenseTransaction.CurrentPage, usersLicenseTransaction.PageSize, usersLicenseTransaction.TotalCount, usersLicenseTransaction.TotalPages);
            return Ok(usersLicenseTransaction);
        }


        [HttpPost("license-return")]
        public async Task<IActionResult> LicenserReturnAsync([FromBody] LicenseInventoriesTransactionDto licenseInventoriesTransactionDto)
        {
            return Ok(await _licenseInventoryService.ReturnUserLicenseAsync(licenseInventoriesTransactionDto, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAccessoryInventoryAsync([FromQuery] int id)
        {
            return Ok(await _licenseInventoryService.DeleteSoftwareLicenseAsync(id));
        }

        #region software for Allocation



        [HttpGet("available-for-allocation")]
        public async Task<IActionResult> GetAvailableSoftware()
        {
            var response = await _licenseInventoryService.GetAvailableSoftwareForAllocationAsync(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(response);
        }
        #endregion

    }
}
