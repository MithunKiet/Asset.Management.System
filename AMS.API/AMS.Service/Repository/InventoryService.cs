using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.Request.Asset.logistics;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Entities.Assets;
using AMS.Model.Entities.Views.Asset;
using AMS.Model.Enums;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.Helper;
using AMS.Service.Helper.Excel;
using AMS.Service.IRepository;
using AMS.Service.Utilities;
using AutoMapper;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;
using System.Data.Common;
using System.Net.NetworkInformation;


namespace AMS.Service.Repository
{
    public class InventoryService(ApplicationDbContext context, IMapper mapper, IConfiguration config,
        UtilityService utilityService, BulkInsertUtility bulkInsertUtility, IdentityContextDto identityContext, ExcelTemplateValidationService validationService,
        AssetInventoryExportService inventoryExportService, ILogger<InventoryService> logger) : IInventoryService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly BulkInsertUtility _bulkInsertUtility = bulkInsertUtility;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly ExcelTemplateValidationService _validationService = validationService;
        private readonly AssetInventoryExportService _inventoryExportService = inventoryExportService;
        private readonly ILogger<InventoryService> _logger = logger;

        #region Asset Inventory
      
        public async Task<Response<AssetInventoryReqDto>> CreateAssetInventoryAsync(AssetInventoryReqDto asset, string userId)
        {
            var userDepartment = await _context.V_AspNetUsers
                .Where(u => u.Id == _identityContext.UserId)
                .Select(s => s.DepartmentName)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(userDepartment))
                throw new InvalidOperationException("User department not found.");

            var procedure = userDepartment.ToLower() switch
            {
                "it" => AssetInventoryProcRegistry.IT,
                "hr" => AssetInventoryProcRegistry.HR,
                "logistics" => AssetInventoryProcRegistry.Logistics,
                _ => throw new ArgumentException(
                        $"No asset inventory procedure defined for department: {userDepartment}")
            };

            return await AssetInventoryCreator.CreateAsync(asset, userId, procedure, _config, _utilityService);
        }

        public async Task<Response<string>> UploadOASDocsAsync(IFormFile file, int assetInvId, string rootPath, string baseUrl)
        {
            if (file == null || file.Length == 0)
                return new Response<string>(null, false, "Invalid file. Please upload a valid document.");

            var assetInventory = await _context.AssetInventories
                .FirstOrDefaultAsync(x => x.Id == assetInvId);

            if (assetInventory == null)
                return new Response<string>(null, false, "Asset inventory not found.");


            // Define directory structure
            string folderPath = Path.Combine(rootPath, "documents", "oas", DateTime.Now.Year.ToString(), DateTime.Now.ToString("MMM"));
            Directory.CreateDirectory(folderPath);

            // Extract file extension safely
            string fileExtension = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(fileExtension))
                return new Response<string>(null, false, "Invalid file type. File must have an extension.");

            // Generate a unique file name
            string fileName = $"oas_{assetInvId}_{DateTime.Now.Ticks}{fileExtension}";

            // Save the file
            string filePath = Path.Combine(folderPath, fileName);
            await using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Construct file URL
            string fileUrl = $"{baseUrl}documents/oas/{DateTime.Now.Year}/{DateTime.Now:MMM}/{fileName}";

            // Save changes
            assetInventory.OASFile = fileUrl;
            await _context.SaveChangesAsync();

            return new Response<string>(fileUrl, true, "File uploaded successfully.");

        }
        public async Task<Response<List<ViewAssetInventoryDto>>> GetAssetInventoryAsync()
        {
            // Query the database for non-deleted designation
            var assetDb = await _context.V_AssetInventories.ToListAsync();
            var asset = _mapper.Map<List<ViewAssetInventoryDto>>(assetDb);
            var message = assetDb.Count != 0 ? $"Number of designation(s) found: {assetDb.Count}" : "No designation found.";
            return new Response<List<ViewAssetInventoryDto>>(asset, assetDb.Count != 0, message: message);

        }
        public async Task<Response<ViewAssetInventoryDto>> GetAssetInventoryByIdAsync(int id)
        {
            var assetDb = await _context.V_AssetInventories.FirstOrDefaultAsync(a => a.Id == id);
            var asset = _mapper.Map<ViewAssetInventoryDto>(assetDb);
            if (asset != null && !string.IsNullOrEmpty(asset.ContactNumber))
                asset.ContactNumber = CommonUtility.MaskContactNumber(asset.ContactNumber);
            var message = asset != null ? "Asset found." : "No asset found.";
            return new Response<ViewAssetInventoryDto>(asset, asset != null, message);
        }
        public async Task<Response<ViewAssetInventoryDto>> GetAssetInventoryBySerialNumberAsync(string serialNumber)
        {
            // Fetch asset by ID
            var assetDb = await _context.V_AssetInventories.FirstOrDefaultAsync(a => a.SerialNumber == serialNumber);

            // Map to DTO (handles null case properly)
            var asset = _mapper.Map<ViewAssetInventoryDto>(assetDb);

            // Prepare response message
            var message = asset != null ? "Asset found." : "No asset found.";

            return new Response<ViewAssetInventoryDto>(asset, asset != null, message);
        }
        public async Task<Response<object>> ValidateAssetExcelAndDumpAsync(Stream fileStream)
        {
            if (fileStream == null || fileStream.Length == 0)
                return new Response<object>(null, false, "No file uploaded. Please select a valid Excel file.");

            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString()).ConfigureAwait(false);
            if (user == null)
                return new Response<object>(null, false, "Invalid user. Unable to process the request.");

            var assetData = ExcelHelper.ConvertExcelToDataTable(fileStream);
            if (assetData == null || assetData.Rows.Count == 0)
                return new Response<object>(null, false, "Uploaded file does not contain any valid records.");

            var requiredColumns = new Dictionary<string, Type>
            {
                { "CreatedBy", typeof(int) },
                { "OrganizationId", typeof(int) },
                { "DepartmentId", typeof(int) }
            };
            _bulkInsertUtility.AddMissingColumns(assetData, requiredColumns);

            if (!int.TryParse(_identityContext.UserId.ToString(), out var createdBy)) createdBy = 0;

            foreach (DataRow row in assetData.Rows)
            {
                row["CreatedBy"] = createdBy;
                row["OrganizationId"] = user.OrganizationId;
                row["DepartmentId"] = user.DepartmentId;
            }

            ExcelHelper.NormalizeColumnNames(assetData);

            var (rowsInserted, requestId) = await _bulkInsertUtility
                .InsertBulkAssetInventoriesAsync(assetData, "AssetInventoryImports", batchSize: 10000)
                .ConfigureAwait(false);

            if (rowsInserted == 0)
                return new Response<object>(null, false, "Validation failed. No records could be staged for import.");

            var invalidEntries = await CheckInvalidAssetEntriesAsync(requestId.ToString()).ConfigureAwait(false);

            if (invalidEntries.Any())
            {
                return new Response<object>(
                    new { RequestId = requestId, InvalidEntries = invalidEntries },
                    false,
                    $"Validation completed. {rowsInserted} records staged, but some records contain invalid or missing master data."
                );
            }

            return new Response<object>(
                new { RequestId = requestId },
                true,
                $"Validation successful. {rowsInserted} records are ready for import. Request ID: {requestId}."
            );
        }
        public async Task<List<InvalidAssetEntryDto>> CheckInvalidAssetEntriesAsync(string requestNumber)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RequestNumber", requestNumber, DbType.String);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var result = await connection.QueryAsync<InvalidAssetEntryDto>(
                "SP_CheckInvalidAssetEntries",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            return result.ToList();
        }
        public async Task<Response<object>> ImportAssetInventoryAsync(string requestNumber, bool updateSapAdminCode, string userId)
        {





            var userDepartment = await _context.V_AspNetUsers
               .Where(u => u.Id == _identityContext.UserId)
               .Select(s => s.DepartmentName)
               .FirstOrDefaultAsync();

            return userDepartment.ToLower() switch
            {

                "logistics" => await AssetInventoryExcelImporter.CreateLogisticsAssetInventoryAsync(requestNumber, updateSapAdminCode, userId, _config, _utilityService),
                _ => await AssetInventoryExcelImporter.CreateDefaultAssetInventoryAsync(requestNumber, updateSapAdminCode, userId, _config, _utilityService),
            };

        }
        private async Task<Response<object>> MapImportedInventoryToUserAsync(string requestNumber, DbConnection connection, DbTransaction transaction)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@RequestNumber", requestNumber);
            parameters.Add("@CreatedBy", _identityContext.UserId);
            parameters.Add("@OrganizationId", _identityContext.OrganizationId);

            try
            {
                int affectedRows = await connection.ExecuteAsync(
                    "SP_MapImportedInventoryToUser",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: transaction // abhi null pass ho raha hai
                ).ConfigureAwait(false);

                _logger.LogInformation(
                    "Mapping completed successfully | RequestNumber={RequestNumber} | RowsAffected={Rows}",
                    requestNumber, affectedRows);

                return new Response<object>(null, true, "Inventory allocation completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error mapping imported inventory | RequestNumber={RequestNumber}", requestNumber);

                return new Response<object>(null, false, $"Error while mapping inventory: {ex.Message}");
            }
        }
        public async Task<Response<LocationDto>> DeleteAssetInventoryAsync(int id, int userId)
        {
            var inventory = await _context.AssetInventories.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (inventory == null)
            {
                return new Response<LocationDto>(null, false, message: "No inventory found.");
            }
            inventory.IsActive = false;
            inventory.IsDeleted = true;
            inventory.DeletedBy = userId;
            inventory.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<LocationDto>(null, true, message: "inventory deleted successfully.");
        }
        public async Task<PagedList<ViewAssetInventoryDto>> RetrievePaginatedAssetInventoriesAsync(AssetInventoryParams inventoryParams, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);

            // Ensure valid pagination parameters
            inventoryParams.PageIndex = Math.Max(inventoryParams.PageIndex, 1);
            inventoryParams.PageSize = Math.Max(inventoryParams.PageSize, 10);

            int pageIndex = Math.Max(inventoryParams.PageIndex, 1);
            int pageSize = Math.Max(inventoryParams.PageSize, 10);

            //Construct the base query with filters applied
            var query = _inventoryExportService.BuildFilteredAssetInventoryQuery(inventoryParams, user);
            // Apply sorting dynamically
            if (!string.IsNullOrWhiteSpace(inventoryParams.Sort))
            {
                bool isDescending = inventoryParams.Sort.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
                string sortColumn = inventoryParams.Sort.Split(' ')[0].ToLower();

                var propertyInfo = typeof(ViewAssetInventoryDto).GetProperty(sortColumn, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (propertyInfo != null)
                {
                    query = isDescending ? query.OrderByDescending(r => EF.Property<object>(r, propertyInfo.Name))
                                          : query.OrderBy(r => EF.Property<object>(r, propertyInfo.Name));
                }
                else
                {
                    query = isDescending ? query.OrderByDescending(r => r.Id) : query.OrderBy(r => r.Id); // Default sorting
                }
            }
            else
            {
                query = query.OrderByDescending(r => r.Id); // Default sorting if none specified
            }
            var sqlQuery = query.ToQueryString();
            Console.WriteLine(sqlQuery);
            // Fetch total count before pagination
            int totalCount = await query.CountAsync();

            // Execute query and map results
            var viewAssetInventories = _mapper.ProjectTo<ViewAssetInventoryDto>(query);
            // Return paginated result
            return await PagedList<ViewAssetInventoryDto>.CreateAsync(viewAssetInventories, inventoryParams.PageIndex, inventoryParams.PageSize);
        }
        public async Task<byte[]> ExcelExportAsync(AssetInventoryParams inventoryParams)
        {
            var userDepartment = _context.V_AspNetUsers
                .Where(u => u.Id == _identityContext.UserId)
                .Select(s => s.DepartmentName)
                .FirstOrDefault()?.ToLower() ?? string.Empty;

            byte[] result = userDepartment switch
            {
                "it" => await _inventoryExportService.ExportITAssetInventoryAsync(inventoryParams),
                "hr" => await _inventoryExportService.ExportITAssetInventoryAsync(inventoryParams),
                "logistics" => await _inventoryExportService.ExportLogisticsAssetInventoryAsync(inventoryParams),
                _ => throw new InvalidOperationException($"Export not supported for department: {userDepartment}")
            };

            return result;
        }
        public async Task<byte[]> ExportAssetInventoryTemplate()
        {
            var userDepartment = _context.V_AspNetUsers
              .Where(u => u.Id == _identityContext.UserId)
              .Select(s => s.DepartmentName)
              .FirstOrDefault();
            var templateType = userDepartment.ToLower() switch
            {
                "it" => TemplateType.IT,
                "hr" => TemplateType.HR,
                "logistics" => TemplateType.Logistics,
                _ => throw new ArgumentException($"No template type defined for department: {userDepartment}"),
            };
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("AssetInventoryTemplate");

            // Get headers and dummy data for the specified template type
            if (!TemplateConfig.Configurations.TryGetValue(templateType, out var config))
            {
                throw new ArgumentException($"Invalid template type: {TemplateType.IT}");
            }
            var headers = config.Headers;
            var dummyData = config.DummyData;

            // Set headers
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
            }

            // Apply header styles
            using (var range = worksheet.Cells[1, 1, 1, headers.Length])
            {
                range.Style.Font.Bold = true;
                range.Style.Font.Color.SetColor(System.Drawing.Color.White);
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 112, 192));
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            }

            // Add dummy data rows
            for (int row = 0; row < dummyData.Length; row++)
            {
                for (int col = 0; col < dummyData[row].Length; col++)
                {
                    worksheet.Cells[row + 2, col + 1].Value = dummyData[row][col];
                }
            }

            // Apply data validations (customize per template if needed)
            await _validationService.ApplyValidationsAsync(worksheet, package.Workbook, templateType);

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Convert to byte array and return

            var stream = new MemoryStream();
            package.SaveAs(stream);
            return stream.ToArray();
        }
        public async Task<PagedList<ViewAssetInventoryDto>> RetrievePaginatedAllocatedAssetInventoriesAsync(AssetInventoryParams inventoryParams, int assetId, bool IsAssigned, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);
            // Ensure valid pagination parameters
            inventoryParams.PageIndex = Math.Max(inventoryParams.PageIndex, 1);
            inventoryParams.PageSize = Math.Max(inventoryParams.PageSize, 10);

            int pageIndex = Math.Max(inventoryParams.PageIndex, 1);
            int pageSize = Math.Max(inventoryParams.PageSize, 10);

            //Construct the base query with filters applied
            var query = _inventoryExportService.BuildFilteredAssetInventoryQuery(inventoryParams, user);
            query = query.Where(q => q.AssetId == assetId && q.IsAssigned == IsAssigned);
            var sqlQuery = query.ToQueryString();
            Console.WriteLine(sqlQuery);
            // Apply sorting dynamically
            if (!string.IsNullOrWhiteSpace(inventoryParams.Sort))
            {
                bool isDescending = inventoryParams.Sort.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
                string sortColumn = inventoryParams.Sort.Split(' ')[0].ToLower();

                var propertyInfo = typeof(ViewAssetInventoryDto).GetProperty(sortColumn, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (propertyInfo != null)
                {
                    query = isDescending ? query.OrderByDescending(r => EF.Property<object>(r, propertyInfo.Name))
                                          : query.OrderBy(r => EF.Property<object>(r, propertyInfo.Name));
                }
                else
                {
                    query = isDescending ? query.OrderByDescending(r => r.Id) : query.OrderBy(r => r.Id); // Default sorting
                }
            }
            else
            {
                query = query.OrderByDescending(r => r.Id); // Default sorting if none specified
            }

            // Fetch total count before pagination
            int totalCount = await query.CountAsync();

            // Execute query and map results
            var viewAssetInventories = _mapper.ProjectTo<ViewAssetInventoryDto>(query);
            // Return paginated result
            return await PagedList<ViewAssetInventoryDto>.CreateAsync(viewAssetInventories, inventoryParams.PageIndex, inventoryParams.PageSize);
        }
        public async Task<Response<IEnumerable<dynamic>>> GetAssetPurchaseSummaryAsync(int userId)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();
            var result = await conn.QueryAsync("SP_GetAssetPurchasePivotLast5Years",
                new { UserId = userId },
                commandType: CommandType.StoredProcedure);

            var isSuccess = result.Any();
            var message = isSuccess ? "Data fetched successfully." : "No records found.";

            return new Response<IEnumerable<dynamic>>(result, isSuccess, message);
        }
        public async Task<Response<string>> MoveAmortizedAssetToInventoryAsync(MoveToInventoryDto request)
        {
            var queryParameters = new DynamicParameters();

            queryParameters.Add("@LoggedUserId", _identityContext.UserId, DbType.Int32);
            queryParameters.Add("@DetailId", request.DetailId, DbType.Int32);
            queryParameters.Add("@AssetId", request.AssetId, DbType.Int32);
            queryParameters.Add("@BrandId", request.BrandId, DbType.Int32);
            queryParameters.Add("@ModelId", request.ModelId, DbType.Int32);
            queryParameters.Add("@SerialNumber", request.SerialNumber, DbType.String);
            queryParameters.Add("@PurchaseDate", request.PurchaseDate, DbType.DateTime);
            queryParameters.Add("@Quantity", request.Quantity, DbType.Int32);
            queryParameters.Add("@OriginalValue", request.OriginalValue, DbType.Decimal);
            queryParameters.Add("@Warranty", request.Warranty, DbType.Int32);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            await connection.ExecuteAsync(
                "SP_TransferAmortizedAssetToInventory",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");
            return new Response<string>(null, status == 1, message);
        }

        #endregion


        #region Asset Configuration
        public async Task<Response<object>> ValidateAssetSerialNumberAsync(string serialNumber, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(serialNumber))
            {
                return Response<object>.Fail("Serial number is required.");
            }


            var normalizedSerial = serialNumber.Trim().ToLowerInvariant();
            if (normalizedSerial.Length > 50) // Adjust based on DB schema
            {
                return Response<object>.Fail("Serial number exceeds maximum length.");
            }

            var asset = await _context.V_AssetInventories
                .AsNoTracking()
                .Where(a => !a.IsDeleted && a.SerialNumber.ToLower() == normalizedSerial && a.OrganizationId == _identityContext.OrganizationId)
                .Select(a => new { a.Id, a.SerialNumber })
                .FirstOrDefaultAsync(cancellationToken);

            if (asset == null)
            {
                return Response<object>.Fail($"Serial number '{serialNumber}' not found.");
            }

            var requestId = Guid.NewGuid().ToString("N");

            return Response<object>.Success(
                new { AssetId = asset.Id, asset.SerialNumber },
                $"Serial number '{serialNumber}' is valid. Request ID: {requestId}");

        }
        public async Task<Response<AssetConfigurationResponse>> GetAssetConfigurationAsync(string serialNumber)
        {
            if (string.IsNullOrWhiteSpace(serialNumber))
                return new Response<AssetConfigurationResponse>(null, false, "Serial number is required.");


            var response = new AssetConfigurationResponse();

            var assetDb = await _context.AssetInventories.Where(f => f.SerialNumber == serialNumber.Trim()).FirstOrDefaultAsync();
            if (assetDb == null)
            {

                return new Response<AssetConfigurationResponse>(response, false, $"Asset not found with Serial Number: {serialNumber}");
            }
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@SerialNumber", serialNumber.Trim(), DbType.String, ParameterDirection.Input);


            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            using (var multi = await connection.QueryMultipleAsync(
                sql: "[dbo].[SP_GetAssetConfiguration]",
                param: queryParameters,
                commandType: CommandType.StoredProcedure
            ))
            {
                response.AssetConfiguration = await multi.ReadFirstOrDefaultAsync<AssetConfigurationDetail>();
                response.AccessoryMappings = (await multi.ReadAsync<AssetAccessoryMapping>()).AsList();
            }

            return new Response<AssetConfigurationResponse>(response, true, "Asset configuration retrieved successfully");
        }
        public async Task<Response<AssetConfigurationRequestDto>> CreateUpdateAssetConfigurationAsync(AssetConfigurationRequestDto assetConfigDto, string userId)
        {
            if (assetConfigDto == null)
            {
                return new Response<AssetConfigurationRequestDto>(null, false, "Asset configuration data is required.");
            }

            if (string.IsNullOrWhiteSpace(userId) || !int.TryParse(userId, out var parsedUserId))
            {
                return new Response<AssetConfigurationRequestDto>(null, false, "Valid user ID is required.");
            }

            try
            {
                var existingConfig = await _context.AssetConfigurations
                    .FirstOrDefaultAsync(a => a.AssetInventoryId == assetConfigDto.AssetInventoryId && !a.IsDeleted);

                if (existingConfig != null)
                {
                    // Update existing configuration
                    _mapper.Map(assetConfigDto, existingConfig);

                    existingConfig.UpdatedBy = parsedUserId;
                    existingConfig.UpdatedDate = DateTime.UtcNow;

                    _context.AssetConfigurations.Update(existingConfig);
                }
                else
                {
                    // Create new configuration
                    var newConfig = _mapper.Map<AssetConfiguration>(assetConfigDto);
                    newConfig.IsActive = true;
                    newConfig.IsDeleted = false;
                    newConfig.CreatedBy = parsedUserId;
                    newConfig.CreatedDate = DateTime.UtcNow;

                    await _context.AssetConfigurations.AddAsync(newConfig);
                    existingConfig = newConfig; // for mapping back to DTO
                }

                await _context.SaveChangesAsync();

                var resultDto = _mapper.Map<AssetConfigurationRequestDto>(existingConfig);
                return new Response<AssetConfigurationRequestDto>(resultDto, true, "Asset configuration saved successfully.");
            }
            catch (Exception)
            {
                // Optionally: return ex.Message in development
                return new Response<AssetConfigurationRequestDto>(null, false, "An error occurred while saving the asset configuration.");
            }
        }
        public async Task<PagedList<ViewAssetInventoryDto>> RetrievePaginatedAssetConfigurationsAsync(AssetInventoryParams inventoryParams, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);

            // Ensure valid pagination parameters
            inventoryParams.PageIndex = Math.Max(inventoryParams.PageIndex, 1);
            inventoryParams.PageSize = Math.Max(inventoryParams.PageSize, 10);

            int pageIndex = Math.Max(inventoryParams.PageIndex, 1);
            int pageSize = Math.Max(inventoryParams.PageSize, 10);

            //Construct the base query with filters applied
            var query = BuildAssetConfigurationQuery(inventoryParams, user);
            // Apply sorting dynamically
            if (!string.IsNullOrWhiteSpace(inventoryParams.Sort))
            {
                bool isDescending = inventoryParams.Sort.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
                string sortColumn = inventoryParams.Sort.Split(' ')[0].ToLower();

                var propertyInfo = typeof(ViewAssetInventoryDto).GetProperty(sortColumn, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (propertyInfo != null)
                {
                    query = isDescending ? query.OrderByDescending(r => EF.Property<object>(r, propertyInfo.Name))
                                          : query.OrderBy(r => EF.Property<object>(r, propertyInfo.Name));
                }
                else
                {
                    query = isDescending ? query.OrderByDescending(r => r.Id) : query.OrderBy(r => r.Id); // Default sorting
                }
            }
            else
            {
                query = query.OrderByDescending(r => r.Id); // Default sorting if none specified
            }

            // Fetch total count before pagination
            int totalCount = await query.CountAsync();

            // Execute query and map results
            var viewAssetInventories = _mapper.ProjectTo<ViewAssetInventoryDto>(query);
            // Return paginated result
            return await PagedList<ViewAssetInventoryDto>.CreateAsync(viewAssetInventories, inventoryParams.PageIndex, inventoryParams.PageSize);
        }
        private IQueryable<ViewAssetInventory> BuildAssetConfigurationQuery(AssetInventoryParams inventoryParams, UserDetailDto user)
        {
            var query = _context.V_AssetInventories
                .Where(r => !r.IsDeleted && r.AssetConfigurationId != null)
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.SAPCode) || r.SAPCode.Contains(inventoryParams.SAPCode))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.AdminAssetCode) || r.AdminAssetCode.Contains(inventoryParams.AdminAssetCode))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.DepartmentAssetCode) || r.DepartmentAssetCode.Contains(inventoryParams.DepartmentAssetCode))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.OASCode) || r.OASCode.Contains(inventoryParams.OASCode))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Status) || r.Status.Contains(inventoryParams.Status))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Asset) || r.Asset.Contains(inventoryParams.Asset))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Branch) || r.Branch.Contains(inventoryParams.Branch))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Location) || r.Location.Contains(inventoryParams.Location))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Department) || r.Department.Contains(inventoryParams.Department))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Processor) || r.Processor.Contains(inventoryParams.Processor))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.RAM) || r.RAM.Contains(inventoryParams.RAM))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Storage) || r.Storage.Contains(inventoryParams.Storage))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Brand) || r.Brand.Contains(inventoryParams.Brand))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Model) || r.Model.Contains(inventoryParams.Model))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.SerialNumber) || r.SerialNumber.Contains(inventoryParams.SerialNumber))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.AssetCondition) || r.AssetCondition.Contains(inventoryParams.AssetCondition))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Remark) || r.Remark.Contains(inventoryParams.Remark))
                .Where(r => !inventoryParams.CreatedDate.HasValue || r.CreatedDate == inventoryParams.CreatedDate);

            bool hasSystemAdminRole = user.Roles.Contains("SystemAdmin");
            bool hasAnyAdminRole = user.Roles.Contains("Admin") || user.Roles.Contains("SuperAdmin");
            bool isInITDepartment = user.DepartmentName == "IT";

            if (!hasSystemAdminRole)
            {
                // Restrict to user's organization
                query = query.Where(record => record.OrganizationId == user.OrganizationId);

                // Restrict to user's department if the user is neither Admin nor in IT department
                if (!(hasAnyAdminRole || isInITDepartment))
                {
                    query = query.Where(record => record.DepartmentId == user.DepartmentId);
                }
            }

            return query;
        }
        public async Task<byte[]> ExportAssetConfigurationTemplate()
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Asset");

            // Define column headers (removed RAM Unit, Storage Unit)
            string[] headers = {
                    "Serial Number", "Processor", "RAM",
                    "Storage", "DataCard", "Bag",
                    "Mouse", "Monitor", "Keyboard", "Charger", "UPS"
                };

            // Set headers and apply styles
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cells[1, i + 1];
                cell.Value = headers[i];
            }

            using (var range = worksheet.Cells[1, 1, 1, headers.Length])
            {
                range.Style.Font.Bold = true;
                range.Style.Font.Color.SetColor(System.Drawing.Color.White);
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 112, 192));
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                range.Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }

            var rnd = new Random();

            var processors = new[] { "Intel i3", "Intel i5", "Intel i7", "AMD Ryzen 3", "AMD Ryzen 5" };
            var rams = new[] { 4, 8, 16, 32 };       // As int
            var storages = new[] { 256, 512, 1024 }; // Use 1024 for 1TB

            var yesNo = new[] { "Yes", "No" };

            for (int row = 2; row <= 7; row++)
            {
                worksheet.Cells[row, 1].Value = $"SampleSN-{row - 1:D3}"; // Serial Number
                worksheet.Cells[row, 2].Value = processors[rnd.Next(processors.Length)]; // Processor

                int ramValue = rams[rnd.Next(rams.Length)];
                worksheet.Cells[row, 3].Value = $"{ramValue} GB"; // RAM with unit text

                int storageValue = storages[rnd.Next(storages.Length)];
                string storageUnit = storageValue >= 1024 ? "TB" : "GB";
                double storageFinalValue = storageValue >= 1024 ? storageValue / 1024.0 : storageValue;

                worksheet.Cells[row, 4].Value = $"{storageFinalValue} {storageUnit}"; // Storage with unit text

                // Accessories: DataCard, Bag, Mouse, Monitor, Keyboard, Charger, UPS
                for (int col = 5; col <= 11; col++)
                {
                    worksheet.Cells[row, col].Value = yesNo[rnd.Next(yesNo.Length)];
                }
            }

            await DataValidationAssetConfiguration(worksheet, package.Workbook);

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            using var stream = new MemoryStream();
            package.SaveAs(stream);
            return stream.ToArray();
        }
        private async Task DataValidationAssetConfiguration(ExcelWorksheet worksheet, ExcelWorkbook workbook)
        {
            var listSheet = workbook.Worksheets.FirstOrDefault(ws => ws.Name == "Lists")
                            ?? workbook.Worksheets.Add("Lists");

            listSheet.Hidden = eWorkSheetHidden.VeryHidden;
            listSheet.Cells.Clear();

            int listColIndex = 1;

            // Helper to apply dropdown validation
            void AddListValidation(string listName, List<string> values, string targetRange)
            {
                ExcelHelper.AddDropdownList(listSheet, worksheet, listName, values, targetRange, listColIndex++);
            }

            // Fetch dropdown data from database
            var processors = await GetDistinctNamesByType("processor");
            var ramUnits = await GetDistinctNamesByType("ram");
            var storageUnits = await GetDistinctNamesByType("storage");

            // Apply validations
            AddListValidation("Processor", processors, "B2:B1000");
            AddListValidation("RAMUnit", ramUnits, "C2:C1000");
            AddListValidation("StorageUnit", storageUnits, "D2:D1000");

            // Yes/No dropdown for accessories
            var yesNoList = new List<string> { "Yes", "No" };
            var accessoryColumns = new Dictionary<string, string>
            {
                { "DataCard", "E2:E1000" },
                { "Bag", "F2:F1000" },
                { "Mouse", "G2:G1000" },
                { "Monitor", "H2:H1000" },
                { "Keyboard", "I2:I1000" },
                { "Charger", "J2:J1000" },
                { "UPS", "K2:K1000" }
            };

            foreach (var kv in accessoryColumns)
            {
                AddListValidation(kv.Key + "YN", yesNoList, kv.Value);
            }

            // Local helper to reduce repeated query code
            async Task<List<string>> GetDistinctNamesByType(string type)
            {
                return await _context.ViewHardwareSpecifications
                    .Where(a => !a.IsDeleted && a.TypeName.ToLower() == type && !string.IsNullOrWhiteSpace(a.Name))
                    .Select(a => a.Name.Trim())
                    .Distinct()
                    .OrderBy(n => n)
                    .ToListAsync();
            }
        }
        public async Task<Response<object>> ValidateAssetConfigurationExcelAndDumpAsync(Stream fileStream, string userId)
        {
            // Validate inputs
            if (fileStream == null || fileStream.Length == 0)
                return new Response<object>(null, false, "Invalid file stream.");

            if (!int.TryParse(userId, out var createdBy))
                return new Response<object>(null, false, "Invalid user ID.");

            var user = await _utilityService.GetUserByIdAsync(userId).ConfigureAwait(false);
            if (user == null)
                return new Response<object>(null, false, "User not found.");

            var assetData = ExcelHelper.ConvertExcelToDataTable(fileStream);
            if (assetData == null || assetData.Rows.Count == 0)
                return new Response<object>(null, false, "No data found in the uploaded file.");

            ExcelHelper.NormalizeColumnNames(assetData);

            AddMissingColumns(assetData, new Dictionary<string, Type>
            {
                ["CreatedBy"] = typeof(int),
                ["OrganizationId"] = typeof(int),
                ["DepartmentId"] = typeof(int),

            });

            // Populate metadata
            foreach (DataRow row in assetData.Rows)
            {
                row["CreatedBy"] = createdBy;
                row["OrganizationId"] = user.OrganizationId;
                row["DepartmentId"] = user.DepartmentId;

            }

            // Convert Yes/No values and rename columns
            MapYesNoColumns(assetData, new Dictionary<string, string>
            {
                ["DataCard"] = "HasDataCard",
                ["Bag"] = "HasLaptopBag",
                ["Mouse"] = "HasMouse",
                ["Monitor"] = "HasMonitor",
                ["Keyboard"] = "HasKeyboard",
                ["Charger"] = "HasCharger",
                ["UPS"] = "HasUPS"
            });

            // Bulk insert
            var (rowsInserted, requestId) = await _bulkInsertUtility.InsertBulkAssetInventoriesAsync(assetData, "AssetConfigurationTemplates", batchSize: 10000)
                .ConfigureAwait(false);

            if (rowsInserted == 0)
                return new Response<object>(null, false, "Bulk insert failed. No records were inserted.");

            // Validate inserted data
            var invalidEntries = await CheckInvalidAssetConfigurationEntriesAsync(requestId.ToString()).ConfigureAwait(false);

            if (invalidEntries.Any())
            {
                return new Response<object>(
                    new { RequestId = requestId, InvalidEntries = invalidEntries },
                    false,
                    $"Imported {rowsInserted} records with issues. Some values do not match master data."
                );
            }

            return new Response<object>(
                new { RequestId = requestId },
                true,
                $"{rowsInserted} records imported successfully. Request ID: {requestId}"
            );
        }
        private static void AddMissingColumns(DataTable table, Dictionary<string, Type> columns)
        {
            foreach (var col in columns)
            {
                if (!table.Columns.Contains(col.Key))
                    table.Columns.Add(col.Key, col.Value);
            }
        }
        private static void MapYesNoColumns(DataTable table, Dictionary<string, string> map)
        {
            foreach (var kvp in map)
            {
                if (!table.Columns.Contains(kvp.Key))
                    continue;

                string original = kvp.Key;
                string renamed = kvp.Value;

                if (!table.Columns.Contains(renamed))
                    table.Columns.Add(renamed, typeof(int));

                foreach (DataRow row in table.Rows)
                {
                    var val = row[original]?.ToString().Trim().ToLowerInvariant();
                    row[renamed] = (val == "yes" || val == "1" || val == "true") ? 1 : 0;
                }

                table.Columns.Remove(original);
            }
        }
        public async Task<List<InvalidAssetEntryDto>> CheckInvalidAssetConfigurationEntriesAsync(string requestNumber)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RequestNumber", requestNumber, DbType.String);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var result = await connection.QueryAsync<InvalidAssetEntryDto>(
                "SP_CheckInvalidAssetConfigurationEntries",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            return [.. result];
        }
        public async Task<Response<string>> ImportAssetConfigurationAsync(string requestNumber, string userId)
        {

            var user = await _utilityService.GetUserByIdAsync(userId).ConfigureAwait(false);
            if (user == null)
                return new Response<string>(null, false, "User not found.");


            // Populate required columns
            int createdBy = int.TryParse(userId, out var parsedUserId) ? parsedUserId : 0;

            // Execute stored procedure for further processing
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RequestNumber", requestNumber, DbType.String);
            queryParameters.Add("@OrganizationId", user.OrganizationId, DbType.Int32);
            queryParameters.Add("@CreatedBy", createdBy, DbType.Int32);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);


            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);
            await connection.ExecuteAsync("SP_ImportAssetConfiguration", queryParameters, commandType: CommandType.StoredProcedure)
                            .ConfigureAwait(false);


            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");
            return new Response<string>(null, status == 1, message);

        }
        #endregion


        #region logistic
        public async Task<Response<List<RepairMaintenanceAssetInventoryDto>>> GetAssetsByIdentifiersAsync(List<string> assetIdentifiers)
        {
            if (assetIdentifiers == null || !assetIdentifiers.Any())
                return new Response<List<RepairMaintenanceAssetInventoryDto>>(null, false, "At least one identifier is required.");

            var query = _context.V_AssetInventoriesMaster
                .Where(r => !r.IsDeleted
                            && r.IsActive
                            && (assetIdentifiers.Contains(r.SerialNumber)
                                || assetIdentifiers.Contains(r.Model)
                                || assetIdentifiers.Contains(r.SAPCode)
                                || assetIdentifiers.Contains(r.AdminAssetCode)
                                || assetIdentifiers.Contains(r.Category)
                                || assetIdentifiers.Contains(r.Asset))
                            && r.DepartmentId == _identityContext.DepartmentId
                            && r.WarehouseId == _identityContext.WarehouseId
                            && r.OwnershipId == 1);

            var viewAssetInventories = await _mapper
                .ProjectTo<RepairMaintenanceAssetInventoryDto>(query)
                .ToListAsync();

            if (viewAssetInventories == null || !viewAssetInventories.Any())
                return new Response<List<RepairMaintenanceAssetInventoryDto>>(null, false, "No assets found for the given identifiers.");

            // ✅ Found identifiers
            var foundIdentifiers = new HashSet<string>(
                viewAssetInventories
                    .SelectMany(r => new[]
                    {
                r.SerialNumber,
                r.Model,
                r.SAPCode,
                r.AdminAssetCode
                    })
                    .Where(x => !string.IsNullOrEmpty(x))
            );

            // ✅ Not found identifiers
            var notFoundIdentifiers = assetIdentifiers
                .Where(id => !foundIdentifiers.Contains(id))
                .Distinct()
                .ToList();

            var totalRequested = assetIdentifiers.Count;
            var totalFound = viewAssetInventories.Count;
            var totalNotFound = notFoundIdentifiers.Count;

            // ✅ Clean formatted message
            string message = $"Total requested: {totalRequested}, Found: {totalFound}, Not found: {totalNotFound}.";
            if (notFoundIdentifiers.Count != 0)
                message += $" Missing identifiers: {string.Join(", ", notFoundIdentifiers)}";

            return new Response<List<RepairMaintenanceAssetInventoryDto>>(viewAssetInventories, true, message);
        }
        public async Task<Response<List<RepairMaintenanceAssetInventoryDto>>> GetEligibleAssetsForRepairAsync(List<string> assetIdentifiers)
        {
            if (assetIdentifiers == null || !assetIdentifiers.Any())
                return new Response<List<RepairMaintenanceAssetInventoryDto>>(null, false, "At least one identifier is required.");

            var assetInventoryIds = await _context.V_AssetRepairMaintenanceItem
           .Where(a => (a.Status == "Pending" || a.Status == "Disposal") && a.WarehouseId == _identityContext.WarehouseId).Select(a => a.AssetInventoryId)
           .ToListAsync();

            var query = _context.V_AssetInventoriesMaster
                .Where(r => !r.IsDeleted
                            && r.IsActive
                            && (assetIdentifiers.Contains(r.SerialNumber)
                                || assetIdentifiers.Contains(r.Model)
                                || assetIdentifiers.Contains(r.SAPCode)
                                || assetIdentifiers.Contains(r.AdminAssetCode)
                                || assetIdentifiers.Contains(r.Category)
                                || assetIdentifiers.Contains(r.Asset))
                            && r.DepartmentId == _identityContext.DepartmentId
                            && r.WarehouseId == _identityContext.WarehouseId
                            //&& r.OwnershipId == 1
                            && !assetInventoryIds.Contains(r.Id));



            var viewAssetInventories = await _mapper
                .ProjectTo<RepairMaintenanceAssetInventoryDto>(query)
                .ToListAsync();

            if (viewAssetInventories == null || viewAssetInventories.Count == 0)
                return new Response<List<RepairMaintenanceAssetInventoryDto>>(null, false, "No assets found for the given identifiers.");

            // ✅ Found identifiers
            var foundIdentifiers = new HashSet<string>(
                viewAssetInventories
                    .SelectMany(r => new[]
                    {
                r.SerialNumber,
                r.Model,
                r.SAPCode,
                r.AdminAssetCode
                    })
                    .Where(x => !string.IsNullOrEmpty(x))
            );

            // ✅ Not found identifiers
            var notFoundIdentifiers = assetIdentifiers
                .Where(id => !foundIdentifiers.Contains(id))
                .Distinct()
                .ToList();

            var totalRequested = assetIdentifiers.Count;
            var totalFound = viewAssetInventories.Count;
            var totalNotFound = notFoundIdentifiers.Count;

            // ✅ Clean formatted message
            string message = $"Total requested: {totalRequested}, Found: {totalFound}, Not found: {totalNotFound}.";
            if (notFoundIdentifiers.Count != 0)
                message += $" Missing identifiers: {string.Join(", ", notFoundIdentifiers)}";

            return new Response<List<RepairMaintenanceAssetInventoryDto>>(viewAssetInventories, true, message);
        }
        public async Task<Response<List<RepairMaintenanceAssetInventoryDto>>> GetEligibleAssetsForTransferAsync(List<string> assetIdentifiers)
        {
            if (assetIdentifiers == null || !assetIdentifiers.Any())
                return new Response<List<RepairMaintenanceAssetInventoryDto>>(null, false, "At least one identifier is required.");

            var assetInventoryIds = await _context.V_TransferDetails
           .Where(a => a.Status != "Acceptance" && a.FromWarehouseId == _identityContext.WarehouseId).Select(a => a.AssetInventoryId)
           .ToListAsync();
            var ownershipList = new int?[] { 1, 2 };

            var query = _context.V_AssetInventoriesMaster
                .Where(r => !r.IsDeleted
                            && r.IsActive
                            && (assetIdentifiers.Contains(r.SerialNumber)
                                || assetIdentifiers.Contains(r.Model)
                                || assetIdentifiers.Contains(r.SAPCode)
                                || assetIdentifiers.Contains(r.AdminAssetCode)
                                || assetIdentifiers.Contains(r.Category)
                                || assetIdentifiers.Contains(r.Asset))
                            && r.DepartmentId == _identityContext.DepartmentId
                            && r.WarehouseId == _identityContext.WarehouseId
                            && ownershipList.Contains(r.OwnershipId)
                            && !assetInventoryIds.Contains(r.Id));

            var viewAssetInventories = await _mapper
                .ProjectTo<RepairMaintenanceAssetInventoryDto>(query)
                .ToListAsync();

            if (viewAssetInventories == null || !viewAssetInventories.Any())
                return new Response<List<RepairMaintenanceAssetInventoryDto>>(null, false, "No assets found for the given identifiers.");

            // ✅ Found identifiers
            var foundIdentifiers = new HashSet<string>(
                viewAssetInventories
                    .SelectMany(r => new[]
                    {
                r.SerialNumber,
                r.Model,
                r.SAPCode,
                r.AdminAssetCode
                    })
                .Where(x => !string.IsNullOrEmpty(x))
            );

            // ✅ Not found identifiers
            var notFoundIdentifiers = assetIdentifiers
                .Where(id => !foundIdentifiers.Contains(id))
                .Distinct()
                .ToList();

            var totalRequested = assetIdentifiers.Count;
            var totalFound = viewAssetInventories.Count;
            var totalNotFound = notFoundIdentifiers.Count;

            // ✅ Clean formatted message
            string message = $"Total requested: {totalRequested}, Found: {totalFound}, Not found: {totalNotFound}.";
            if (notFoundIdentifiers.Count != 0)
                message += $" Missing identifiers: {string.Join(", ", notFoundIdentifiers)}";

            return new Response<List<RepairMaintenanceAssetInventoryDto>>(viewAssetInventories, true, message);
        }
        public async Task<Response<List<RepairMaintenanceAssetInventoryDto>>> GetEligibleAssetsForDisposalAsync(List<string> assetIdentifiers)
        {
            if (assetIdentifiers == null || assetIdentifiers.Count == 0)
                return new Response<List<RepairMaintenanceAssetInventoryDto>>(null, false, "At least one identifier is required.");

            var statuses = new List<string>
                                {
                                    "Pending", "Approved", "Rejected", "QuotationUploaded",
                                    "OASCodeUpdated", "Disposal", "Disposed"
                                };

            var assetInventoryIds = await _context.V_AssetDisposalRequestDetails
                .Where(a => statuses.Contains(a.Status)
                         && a.WarehouseId == _identityContext.WarehouseId)
                .Select(a => a.AssetInventoryId)
                .ToListAsync();


            var excludedStatuses = new int?[] { 4, 5 };
            var ownershipList = new int?[] { 1, 2 };

            var query = _context.V_AssetInventoriesMaster
                .Where(r => !r.IsDeleted
                            && r.IsActive
                            && !excludedStatuses.Contains(r.AssetStatusId)
                            && (assetIdentifiers.Contains(r.SerialNumber)
                                || assetIdentifiers.Contains(r.Model)
                                || assetIdentifiers.Contains(r.SAPCode)
                                || assetIdentifiers.Contains(r.AdminAssetCode)
                                || assetIdentifiers.Contains(r.Category)
                                || assetIdentifiers.Contains(r.Asset))
                            && r.DepartmentId == _identityContext.DepartmentId
                            && r.WarehouseId == _identityContext.WarehouseId
                            && ownershipList.Contains(r.OwnershipId)
                            && !assetInventoryIds.Contains(r.Id));

            var viewAssetInventories = await _mapper
                .ProjectTo<RepairMaintenanceAssetInventoryDto>(query)
                .ToListAsync();

            if (viewAssetInventories == null || !viewAssetInventories.Any())
                return new Response<List<RepairMaintenanceAssetInventoryDto>>(null, false, "No assets found for the given identifiers.");

            // ✅ Found identifiers
            var foundIdentifiers = new HashSet<string>(
                viewAssetInventories
                    .SelectMany(r => new[]
                    {
                r.SerialNumber,
                r.Model,
                r.SAPCode,
                r.AdminAssetCode
                    })
                .Where(x => !string.IsNullOrEmpty(x))
            );

            // ✅ Not found identifiers
            var notFoundIdentifiers = assetIdentifiers
                .Where(id => !foundIdentifiers.Contains(id))
                .Distinct()
                .ToList();

            var totalRequested = assetIdentifiers.Count;
            var totalFound = viewAssetInventories.Count;
            var totalNotFound = notFoundIdentifiers.Count;

            // ✅ Clean formatted message
            string message = $"Total requested: {totalRequested}, Found: {totalFound}, Not found: {totalNotFound}.";
            if (notFoundIdentifiers.Count != 0)
                message += $" Missing identifiers: {string.Join(", ", notFoundIdentifiers)}";

            return new Response<List<RepairMaintenanceAssetInventoryDto>>(viewAssetInventories, true, message);
        }
        #endregion


    }

}
