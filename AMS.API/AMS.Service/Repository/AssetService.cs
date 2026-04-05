using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Asset;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Assets;
using AMS.Model.Response;
using AMS.Service.Helper;
using AMS.Service.Helper.resource;
using AMS.Service.IRepository;
using Dapper;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;
using System.Data.Common;
using System.Web;

namespace AMS.Service.Repository
{
    public class AssetService(ApplicationDbContext context, IConfiguration config, UtilityService utilityService, IInventoryService inventoryService,
         GenrateBarQRCode genrateQRCode, IdentityContextDto identityContext, ILogger<AssetService> logger) : IAssetService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IInventoryService _inventoryService = inventoryService;
        private readonly GenrateBarQRCode _qrCodeGenerator = genrateQRCode;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly ILogger<AssetService> _logger = logger;

        #region Asset Masters
        public async Task<Response<AssetMasterDto>> CreateAssetAsync(AssetMasterDto asset)
        {
            var user = await _utilityService.GetUserByIdAsync(asset.CreatedBy.ToString());
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", asset.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", asset.Name);
            //queryParameters.Add("@Code", asset.Code);
            queryParameters.Add("@TypeId", asset.TypeId);
            queryParameters.Add("@AssetCategoryId", asset.AssetCategoryId);
            queryParameters.Add("@CategoryId", asset.CategoryId);
            queryParameters.Add("@OrganizationId", user.OrganizationId);
            queryParameters.Add("@DepartmentId", user.DepartmentId);
            queryParameters.Add("@CreatedBy", asset.CreatedBy);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageAsset", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                asset.Id = queryParameters.Get<int>("Id");
            }
            return new Response<AssetMasterDto>(asset, status == 1, message: message);
        }

        public async Task<Response<List<AssetDto>>> GetAssetAsync()
        {
            // Fetch non-deleted assets with their related types and categories
            var assets = await _context.AssetMasters
                .Where(a => !a.IsDeleted)
                .Join(
                    _context.TypeMasters,
                    asset => asset.TypeId,
                    type => type.Id,
                    (asset, type) => new { asset, type }
                )
                .Join(
                    _context.CategoryMasters,
                    combined => combined.asset.CategoryId,
                    category => category.Id,
                    (combined, category) => new AssetDto
                    {
                        Id = combined.asset.Id,
                        Name = combined.asset.Name,
                        Code = combined.asset.Code,
                        TypeId = combined.asset.TypeId.Value,
                        Type = combined.type.Name,
                        CategoryId = combined.asset.CategoryId.Value,
                        CategoryName = category.Name,
                        IsActive = combined.asset.IsActive,
                        DisplayOrder = combined.asset.DisplayOrder,
                        CreatedDate = combined.asset.CreatedDate
                        // AssetCategoryId =combined.asset.AssetCategoryId
                    }
                )
                .ToListAsync();

            var count = assets.Count;
            var message = count > 0
                ? $"Number of asset(s) found: {count}"
                : "No assets found.";

            return new Response<List<AssetDto>>(assets, count > 0, message);
        }

        public async Task<Response<List<AssetDto>>> GetActiveAssetAsync()
        {
            // Fetch non-deleted assets with their related types and categories
            var assets = await _context.AssetMasters
                .Where(a => !a.IsDeleted && a.IsActive == true)
                .Join(
                    _context.TypeMasters,
                    asset => asset.TypeId,
                    type => type.Id,
                    (asset, type) => new { asset, type }
                )
                .Join(
                    _context.CategoryMasters,
                    combined => combined.asset.CategoryId,
                    category => category.Id,
                    (combined, category) => new AssetDto
                    {
                        Id = combined.asset.Id,
                        Name = combined.asset.Name,
                        Code = combined.asset.Code,
                        TypeId = combined.asset.TypeId.Value,
                        Type = combined.type.Name,
                        CategoryId = combined.asset.CategoryId.Value,
                        CategoryName = category.Name,
                        IsActive = combined.asset.IsActive,
                        DisplayOrder = combined.asset.DisplayOrder,
                        CreatedDate = combined.asset.CreatedDate
                    }
                )
                .ToListAsync();

            var count = assets.Count;
            var message = count > 0
                ? $"Number of asset(s) found: {count}"
                : "No assets found.";

            return new Response<List<AssetDto>>(assets, count > 0, message);
        }

        public async Task<Response<List<AssetDto>>> GetAssetByUserContextAsync()
        {
            var models = new List<AssetDto>(); // Use a descriptive name for the list
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", _identityContext.UserId);
            queryParameters.Add("@OrganizationId", _identityContext.OrganizationId);
            queryParameters.Add("@DepartmentId", _identityContext.DepartmentId);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.QueryMultipleAsync(sql: "SP_GetAssets", param: queryParameters, commandType: CommandType.StoredProcedure);
                models = [.. results.Read<AssetDto>()]; // Assuming SP_GetModel returns a list of ModelDto
            }
            var message = models.Count > 0 ? $"Number of model(s) found: {models.Count}" : "No assets found.";
            return new Response<List<AssetDto>>(models, models.Any(), message: message); // Return the list of models
        }

        public async Task<Response<AssetDto>> UpdateAssetStatusAsync(int id, int userId)
        {
            var assetDb = await _context.AssetMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (assetDb == null)
            {
                return new Response<AssetDto>(null, false, message: "No asset found.");
            }
            assetDb.IsActive = !assetDb.IsActive;
            assetDb.UpdatedBy = userId;
            assetDb.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var branchDto = new AssetDto
            {
                Id = assetDb.Id,
                Name = assetDb.Name,
                IsActive = assetDb.IsActive,

            };
            return new Response<AssetDto>(branchDto, true, message: "Asset status updated successfully.");
        }

        public async Task<Response<List<AssetBrandDto>>> GetAssetsByBrandAsync(int brandId)
        {
            var query = await _context.AssetBrandMapping
                       .Where(abm => abm.BrandId == brandId)
                       .Join(_context.AssetMasters.Where(r => !r.IsDeleted && r.IsActive == true),
                             abm => abm.AssetId,
                             am => am.Id,
                             (abm, am) => new { abm, am })  // Intermediate projection to avoid multiple joins in one step
                       .Join(_context.BrandMasters.Where(r => !r.IsDeleted && r.IsActive == true),
                             temp => temp.abm.BrandId,
                             bm => bm.Id,
                             (temp, bm) => new AssetBrandDto
                             {
                                 AssetId = temp.abm.AssetId,
                                 AssetCode = temp.am.Code,
                                 AssetName = temp.am.Name,
                                 BrandId = temp.abm.BrandId,
                                 BrandCode = bm.Code,
                                 BrandName = bm.Name
                             })
                       .ToListAsync();
            // 2. Generate a meaningful message based on the result
            var found = query.Count != 0;
            var message = found
                ? $"Number of brand(s) found: {query.Count}"
                : "No brand found.";

            // 3. Return the result wrapped in your generic Response type
            return new Response<List<AssetBrandDto>>(query, found, message);
        }

        public async Task<Response<AssetDto>> DeleteAssetAsync(int id, int userId)
        {
            var assetDb = await _context.AssetMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (assetDb == null)
            {
                return new Response<AssetDto>(null, false, message: "No asset found.");
            }
            assetDb.IsActive = false;
            assetDb.IsDeleted = true;
            assetDb.DeletedBy = userId;
            assetDb.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<AssetDto>(null, true, message: "Asset deleted successfully.");
        }

        public async Task<Response<List<AssetCategoryMasterDto>>> GetAssetCategoryAsync(string userId)
        {
            // Validate user existence
            var user = await _utilityService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return Response<List<AssetCategoryMasterDto>>.Fail("No asset category found.");
            }

            // Determine if the user is a System Admin
            bool isSystemAdmin = user.Roles?.Contains("SystemAdmin") ?? false;

            // Query asset categories with necessary filters
            var query = _context.AssetCategoryMasters
                .Where(a => !a.IsDeleted && a.IsActive);

            if (!isSystemAdmin)
            {
                query = query.Where(a =>
                    a.OrganizationId == user.OrganizationId &&
                    a.DepartmentId == user.DepartmentId);
            }

            // Execute the query and map results
            var assetCategories = await query
                .Select(a => new AssetCategoryMasterDto
                {
                    Id = a.Id,
                    Code = a.Code,
                    Name = a.Name,
                    OrganizationId = a.OrganizationId,
                    DepartmentId = a.DepartmentId
                })
                .ToListAsync();

            return assetCategories.Any()
                ? Response<List<AssetCategoryMasterDto>>.Success(assetCategories, $"Number of asset(s) found: {assetCategories.Count}")
                : Response<List<AssetCategoryMasterDto>>.Fail("No assets found.");
        }

        public async Task<Response<string>> FatchDepartmentAssetCodeAsync(int ownershipId , int assetId, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return new Response<string>(null, false, "User not found.");
            }

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@OrganizationId", user.OrganizationId);
            queryParameters.Add("@AssetMasterId", assetId);
            queryParameters.Add("@OwnershipMasterId", ownershipId);
            queryParameters.Add("@CreatedUserId", _identityContext.UserId);
            queryParameters.Add("@GeneratedAssetCode", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            await connection.ExecuteAsync("SP_GetDepartmentAssetCode", queryParameters, commandType: CommandType.StoredProcedure);

            var departmentAssetCode = queryParameters.Get<string>("@GeneratedAssetCode");

            bool isSuccess = !string.IsNullOrEmpty(departmentAssetCode);
            return new Response<string>(departmentAssetCode, isSuccess, isSuccess ? "Success" : "No asset code found.");
        }

        public async Task<Response<string>> FatchSapCodeAsync(int ownershipId, int assetId, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return new Response<string>(null, false, "User not found.");
            }

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@OrganizationId", user.OrganizationId);
            queryParameters.Add("@AssetMasterId", assetId);
            queryParameters.Add("@OwnershipMasterId", ownershipId);
            queryParameters.Add("@CreatedUserId", _identityContext.UserId);
            queryParameters.Add("@GeneratedAssetCode", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            await connection.ExecuteAsync("SP_GetAutoSAPCode", queryParameters, commandType: CommandType.StoredProcedure);

            var departmentAssetCode = queryParameters.Get<string>("@GeneratedAssetCode");

            bool isSuccess = !string.IsNullOrEmpty(departmentAssetCode);
            return new Response<string>(departmentAssetCode, isSuccess, isSuccess ? "Success" : "No asset code found.");
        }



        #region  Generate Asset QR Code

        public async Task<byte[]> GenerateAssetQRCodeAsync(string serialNumber, string referer, string projectRoot)
        {
            _logger.LogInformation("Starting QR code generation for asset. SerialNumber: {SerialNumber}, Referer: {Referer}, ProjectRoot: {ProjectRoot}", serialNumber, referer, projectRoot);

            ValidateInputs(serialNumber, referer, projectRoot);

            var asset = await GetAssetBySerialNumberAsync(serialNumber);

            if (asset == null)
            {
                _logger.LogWarning("Asset not found for SerialNumber: {SerialNumber}", serialNumber);
                return null;
            }

            var qrCodePath = ResolveQrLogoPath(projectRoot);
            var approvalUrl = BuildApprovalUrl(asset.Id.Value, referer);

            _logger.LogInformation("Generating QR code with ApprovalUrl: {ApprovalUrl} and QrLogoPath: {QrLogoPath}", approvalUrl, qrCodePath);

            var qrCodeBytes = _qrCodeGenerator.GenerateQRCodeWithLogo(approvalUrl, qrCodePath);

            _logger.LogInformation("QR code generation successful for AssetId: {AssetId}", asset.Id.Value);

            return qrCodeBytes;

        }
        private static void ValidateInputs(string serialNumber, string referer, string projectRoot)
        {
            if (string.IsNullOrWhiteSpace(serialNumber))
                throw new ArgumentNullException(nameof(serialNumber));
            if (string.IsNullOrWhiteSpace(referer))
                throw new ArgumentNullException(nameof(referer));
            if (string.IsNullOrWhiteSpace(projectRoot))
                throw new ArgumentNullException(nameof(projectRoot));
        }
        private async Task<ViewAssetInventoryDto> GetAssetBySerialNumberAsync(string serialNumber)
        {
            var response = await _inventoryService.GetAssetInventoryBySerialNumberAsync(serialNumber);
            if (response == null || !response.IsSucceeded)
                throw new InvalidOperationException($"Asset with serial number {serialNumber} not found.");
            return response.Data;
        }
        private static string ResolveQrLogoPath(string projectRoot)
        {
            const string qrCodeFileName = "qrlogo.jpg";
            const string mediaFolder = "media";
            const string assetsFolder = "assets";
            return Path.Combine(projectRoot, assetsFolder, mediaFolder, qrCodeFileName);
        }
        private static string BuildApprovalUrl(int assetInventoryId, string referer)
        {
            string approvalPath = LocalizationService.GetLocalizedString("assetInfoPath");
            string encrypted = AesEncryption.Encrypt(assetInventoryId.ToString());
            return $"{referer.TrimEnd('/')}/{approvalPath.TrimStart('/')}{HttpUtility.UrlEncode(encrypted)}";
        }
        #endregion
        #endregion

        #region Asset Name Variation
        public async Task<Response<object>> GetAssetQRLabelDataAsync1(AssetQRFilterDataDto assetReq, string referer, string projectRoot)
        {
            var query = _context.AssetInventories.AsQueryable();

            // Apply filters
            if (assetReq.BranchId > 0)
                query = query.Where(a => a.BranchId == assetReq.BranchId);

            if (assetReq.LocationId > 0)
                query = query.Where(a => a.LocationId == assetReq.LocationId);

            if (assetReq.AssetId > 0)
                query = query.Where(a => a.AssetId == assetReq.AssetId);

            if (assetReq.BrandId > 0)
                query = query.Where(a => a.BrandId == assetReq.BrandId);

            if (assetReq.ModelId > 0)
                query = query.Where(a => a.ModelId == assetReq.ModelId);

            if (assetReq.DepartmentId > 0)
                query = query.Where(a => a.DepartmentId == assetReq.DepartmentId);

            if (!string.IsNullOrWhiteSpace(assetReq.AdminAssetCode))
                query = query.Where(a => a.AdminAssetCode == assetReq.AdminAssetCode.Trim());

            if (!string.IsNullOrWhiteSpace(assetReq.SerialNumber))
                query = query.Where(a => a.SerialNumber == assetReq.SerialNumber.Trim());

            if (assetReq.DateFrom.HasValue)
                query = query.Where(a => a.PurchaseDate >= assetReq.DateFrom.Value);

            if (assetReq.DateTo.HasValue)
                query = query.Where(a => a.PurchaseDate <= assetReq.DateTo.Value);

            // Fetch filtered data
            var assetList = await query
                .Select(a => new
                {
                    a.Id,
                    a.SerialNumber,
                    a.AdminAssetCode
                })
                .ToListAsync();

            if (assetList == null || !assetList.Any())
            {
                return new Response<object>(null, false, "No assets found.");
            }

            // Resolve logo path if required (though unused here)
            var qrCodePath = ResolveQrLogoPath(projectRoot);

            // Build response
            var result = assetList.Select(a => new
            {
                a.SerialNumber,
                a.AdminAssetCode,
                URL = BuildApprovalUrl(a.Id, referer)
            }).ToList();

            return new Response<object>(result, true, "Asset QR code data retrieved successfully.");
        }

        public async Task<Response<object>> GetAssetQRLabelDataAsync(AssetQRFilterDataDto assetReq, string referer, string projectRoot)
        {
            var parameters = new
            {
                assetReq.BranchId,
                assetReq.LocationId,
                assetReq.AssetId,
                assetReq.BrandId,
                assetReq.ModelId,
                assetReq.DepartmentId,
                assetReq.AdminAssetCode,
                assetReq.SerialNumber,
                assetReq.DateFrom,
                assetReq.DateTo,
                _identityContext.UserId,
                assetReq.AssignedAssetsOnly
            };

            List<AssetQRDataDto> assetList;

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();

                assetList = [.. (await connection.QueryAsync<AssetQRDataDto>(
                    sql: "SP_GetAssetQRLabelData",
                    param: parameters,
                    commandType: CommandType.StoredProcedure
                ))]
                ;
            }

            if (assetList == null || !assetList.Any())
            {
                return new Response<object>(null, false, "No assets found.");
            }

            var qrCodePath = ResolveQrLogoPath(projectRoot);

            var result = assetList.Select(a => new
            {
                a.AssetName,
                a.SerialNumber,
                a.DepartmentAssetCode,
                a.AdminAssetCode,
                URL = BuildApprovalUrl(a.Id, referer)
            }).ToList();

            return new Response<object>(result, true, "Asset QR code data retrieved successfully.");
        }

        #endregion


        #region Asset Name Variation

        public async Task<Response<AssetDescriptionReqDto>> CreateAssetDescriptionAsync(AssetDescriptionReqDto asset)
        {
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", asset.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", asset.Name);
            //queryParameters.Add("@Code", asset.Code);
            queryParameters.Add("@AssetId", asset.AssetId);
            queryParameters.Add("@CreatedBy", asset.CreatedBy);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageAsset", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                asset.Id = queryParameters.Get<int>("Id");
            }
            return new Response<AssetDescriptionReqDto>(asset, status == 1, message: message);
        }
        public async Task<Response<List<AssetNameVariationViewDto>>> GetAssetDescriptionAsync()
        {
            // Fetch non-deleted assets with their related types and categories
            var assetVariations = await (from b in _context.AssetNameVariations
                                         join r in _context.AssetMasters on b.AssetId equals r.Id
                                         where !b.IsDeleted
                                         select new AssetNameVariationViewDto
                                         {
                                             Id = b.Id,
                                             Name = b.Name,
                                             Code = b.Code,
                                             AssetId = b.AssetId,
                                             AssetName = r.Name,
                                             IsActive = b.IsActive,
                                             DisplayOrder = b.DisplayOrder
                                         }).ToListAsync();

            var message = assetVariations.Count != 0 ? $"Number of asset variation(s) found: {assetVariations.Count}" : "No asset variationvariation found.";

            return new Response<List<AssetNameVariationViewDto>>(assetVariations, assetVariations.Count != 0, message: message);

        }
        public async Task<Response<AssetNameVariationViewDto>> UpdateAssetDescriptionStatusAsync(int id, int userId)
        {
            var assetVariations = await _context.AssetNameVariations.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (assetVariations == null)
            {
                return new Response<AssetNameVariationViewDto>(null, false, message: "No asset variation found.");
            }
            assetVariations.IsActive = !assetVariations.IsActive;
            assetVariations.UpdatedBy = userId;
            assetVariations.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var branchDto = new AssetNameVariationViewDto
            {
                Id = assetVariations.Id,
                Name = assetVariations.Name,
                IsActive = assetVariations.IsActive,

            };
            return new Response<AssetNameVariationViewDto>(branchDto, true, message: "asset variation status updated successfully.");
        }
        public async Task<Response<AssetNameVariationViewDto>> DeleteAssetDescriptionAsync(int id, int userId)
        {
            var assetVariations = await _context.AssetNameVariations.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (assetVariations == null)
            {
                return new Response<AssetNameVariationViewDto>(null, false, message: "No asset variation found.");
            }
            assetVariations.IsActive = false;
            assetVariations.IsDeleted = true;
            assetVariations.DeletedBy = userId;
            assetVariations.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<AssetNameVariationViewDto>(null, true, message: "asset variation deleted successfully.");
        }
        public async Task<byte[]> ExcelExportAsync()
        {
            var assets = await _context.AssetMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new AssetDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Code = r.Code,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                    CreatedDate = r.CreatedDate
                }).ToListAsync();

            // Create an Excel package
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Assets");

            // Add header row
            worksheet.Cells[1, 1].Value = "Code";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "Is Active";
            worksheet.Cells[1, 4].Value = "Created Date";
            worksheet.Cells["A1:D1"].AutoFilter = true;
            // Add data rows
            for (int i = 0; i < assets.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = assets[i].Code; // Code column
                worksheet.Cells[i + 2, 2].Value = assets[i].Name; // Name column
                worksheet.Cells[i + 2, 3].Value = assets[i].IsActive ? "Yes" : "No"; // IsActive column
                worksheet.Cells[i + 2, 4].Value = assets[i].CreatedDate.ToString("dd-MM-yyyy"); // CreatedDate column
                worksheet.Cells[i + 2, 4].Style.Numberformat.Format = "dd-MM-yyyy";
            }

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            // Return the Excel file as a byte array
            return package.GetAsByteArray();
        }
        public async Task<Response<List<AssetCategoryMasterDto>>> GetAssetsCategoryMasterAsync()
        {
            var assetCategoryMaster = await (from b in _context.AssetCategoryMasters
                                             where !b.IsDeleted
                                             select new AssetCategoryMasterDto
                                             {
                                                 Id = b.Id,
                                                 Name = b.Name,
                                                 Code = b.Code
                                             }).ToListAsync();

            var message = assetCategoryMaster.Count != 0 ? $"Number of asset variation(s) found: {assetCategoryMaster.Count}" : "No asset variationvariation found.";

            return new Response<List<AssetCategoryMasterDto>>(assetCategoryMaster, assetCategoryMaster.Count != 0, message: message);
        }


        #endregion

        public async Task<byte[]> ExportAssetReportAsync(AssetFilterDataDto filter)
        {
            // 🔹 Fetch filtered data
            var result = await FetchFilteredAssetReportAsync(filter);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Asset Detail");

            string[] headers = {
                "Id", "Asset", "Asset Type", "Asset Category", "Brand",
                "Model", "Admin AssetCode", "Department AssetCode", "Serial Number", "Branch",
                 "Location", "Department", "Region" ,
                "Asset Condition","Asset Status","Status",
                "SAP Code","OAS Code","Quantity","Purchase Date","EndOfLife Date","Original Value","Warranty",
                "Useful Life Years","Usage Status","Remark","Last User Id","Workday Id","Employee Code",
                "Last Assigned User","Email","HR Position","Contact Number","Allocated Date","Previously User"

            };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cells[1, i + 1];
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }

            // 🔹 Write data rows
            int row = 2;
            foreach (var item in result)
            {
                worksheet.Cells[row, 1].Value = item.Id;
                worksheet.Cells[row, 2].Value = item.Asset;
                worksheet.Cells[row, 3].Value = item.AssetType;
                worksheet.Cells[row, 4].Value = item.AssetCategory;
                worksheet.Cells[row, 5].Value = item.Brand;
                worksheet.Cells[row, 6].Value = item.Model;
                worksheet.Cells[row, 7].Value = item.AdminAssetCode;
                worksheet.Cells[row, 8].Value = item.DepartmentAssetCode;
                worksheet.Cells[row, 9].Value = item.SerialNumber;
                worksheet.Cells[row, 10].Value = item.Branch;
                worksheet.Cells[row, 11].Value = item.Location;
                worksheet.Cells[row, 12].Value = item.Department;
                worksheet.Cells[row, 13].Value = item.Region;
                worksheet.Cells[row, 14].Value = item.AssetCondition;
                worksheet.Cells[row, 15].Value = item.AssetStatus;
                worksheet.Cells[row, 16].Value = item.Status;
                worksheet.Cells[row, 17].Value = item.SAPCode;
                worksheet.Cells[row, 18].Value = item.OASCode;
                worksheet.Cells[row, 19].Value = item.Quantity;
                worksheet.Cells[row, 20].Value = item.PurchaseDate;
                worksheet.Cells[row, 21].Value = item.EndOfLifeDate;
                worksheet.Cells[row, 22].Value = item.OriginalValue;
                worksheet.Cells[row, 23].Value = item.Warranty;
                worksheet.Cells[row, 24].Value = item.UsefulLifeYears;
                worksheet.Cells[row, 25].Value = item.UsageStatus;
                worksheet.Cells[row, 26].Value = item.Remark;
                worksheet.Cells[row, 27].Value = item.LastUserId;
                worksheet.Cells[row, 28].Value = item.WorkdayId;
                worksheet.Cells[row, 29].Value = item.EmployeeCode;
                worksheet.Cells[row, 30].Value = item.LastAssignedUser;
                worksheet.Cells[row, 31].Value = item.EMail;
                worksheet.Cells[row, 32].Value = item.HRPosition;
                worksheet.Cells[row, 33].Value = item.ContactNumber;
                worksheet.Cells[row, 34].Value = item.AllocatedDate;
                worksheet.Cells[row, 35].Value = item.PreviouslyUser;

                row++;
            }

            // 🔹 Format date columns
            if (result.Any())
            {
                int totalRows = result.Count + 1; // +1 for header row

                worksheet.Cells[$"AA2:AA{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Purchase Date
                worksheet.Cells[$"AB2:AB{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Allocated Date
                worksheet.Cells[$"AO2:AO{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // EndOfLife Date
            }

            // 🔹 Auto-fit all columns first
            if (worksheet.Dimension != null)
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // 🔹 Fix width for columns Q (Part) and R (Remarks)
            worksheet.Column(14).Width = 25; // Q → Part
            worksheet.Column(16).Width = 45; // R → Remarks
            worksheet.Column(17).Style.WrapText = true;
            worksheet.Column(18).Style.WrapText = true;
            // 🔹 Add Excel table for better UI
            string lastCol = ExcelCellAddress.GetColumnLetter(headers.Length);
            string tableRange = $"A1:{lastCol}{result.Count + 1}";
            var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "AssetReportTable");
            table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
            table.ShowFilter = true;

            return package.GetAsByteArray();
        }


        private async Task<List<AssetDataDto>> FetchFilteredAssetReportAsync(AssetFilterDataDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@BranchId", filter.BranchId);
            queryParameters.Add("@LocationId", filter.LocationId);
            queryParameters.Add("@AssetId", filter.AssetId);
            queryParameters.Add("@BrandId", filter.BrandId);
            queryParameters.Add("@ModelId", filter.ModelId);
            queryParameters.Add("@DepartmentId", filter.DepartmentId);
            queryParameters.Add("@AdminAssetCode", filter.AdminAssetCode);
            queryParameters.Add("@SerialNumber", filter.SerialNumber);
            queryParameters.Add("@DateFrom", filter.DateFrom);
            queryParameters.Add("@DateTo", filter.DateTo);
            queryParameters.Add("@EmpTypeId", filter.EmpTypeId);
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var result = await connection.QueryAsync<AssetDataDto>(
                "SP_ReportAssetDetail",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            return [.. result];
        }

    }
}
