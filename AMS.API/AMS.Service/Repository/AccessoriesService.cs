using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Exports;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request.Accessories;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.Accessory;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Entities.Views.Accessories;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.Helper;
using AMS.Service.Helper.Excel;
using AMS.Service.IRepository;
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
using System.Reflection;

namespace AMS.Service.Repository
{
    public class AccessoryService(ApplicationDbContext context, IMapper mapper, IConfiguration config,
        UtilityService utilityService, ILogger<AccessoryService> logger, IdentityContextDto identityContext, BulkInsertUtility bulkInsertUtility) : IAccessoryService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly ILogger<AccessoryService> _logger = logger;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly BulkInsertUtility _bulkInsertUtility = bulkInsertUtility;


        #region Accessory
        public async Task<Response<AccessoryMasterReqDto>> CreateAsync(AccessoryMasterReqDto vendor)
        {
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", vendor.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", vendor.Name);
            queryParameters.Add("@CreatedBy", vendor.CreatedBy);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageAccessory", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                vendor.Id = queryParameters.Get<int>("Id");
                if (vendor.Id > 0)
                {
                    var accessory = await _context.AccessoryMasters.Where(a => a.Id == vendor.Id).FirstOrDefaultAsync();
                    vendor.Code = accessory.Code;
                    await UpsertOrgDeptAccessoryMappingAsync(0, vendor.Id, vendor.CreatedBy);
                }
            }

            return new Response<AccessoryMasterReqDto>(vendor, status == 1, message: message);
        }

        private async Task<string> UpsertOrgDeptAccessoryMappingAsync(int id, int accessoryId, int userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId.ToString());

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id, DbType.Int32);
            parameters.Add("@OrganizationId", user.OrganizationId, DbType.Int32);
            parameters.Add("@DepartmentId", user.DepartmentId, DbType.Int32);
            parameters.Add("@AccessoryId", accessoryId, DbType.Int32);
            parameters.Add("@UserId", userId, DbType.Int32);

            connection.Open();

            // Execute stored procedure
            var result = await connection.ExecuteScalarAsync<string>(
                "SP_UpsertOrgDeptAccessoryMapping",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result ?? "Operation completed.";

        }

        public async Task<PagedList<AccessoryMasterDto>> RetrievePaginatedAccessoryAsync(AccessoryMasterParam accessoryParams, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);

            accessoryParams.PageIndex = Math.Max(accessoryParams.PageIndex, 1);
            accessoryParams.PageSize = Math.Max(accessoryParams.PageSize, 10);

            var query = BuildAssetInventoryQuery(accessoryParams, user);

            // Apply dynamic sorting
            if (!string.IsNullOrWhiteSpace(accessoryParams.Sort))
            {
                bool isDescending = accessoryParams.Sort.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
                string sortColumn = accessoryParams.Sort.Split(' ')[0];

                var propertyInfo = typeof(VendorMasterDto).GetProperty(sortColumn, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (propertyInfo != null)
                {
                    query = isDescending
                        ? query.OrderByDescending(r => EF.Property<object>(r, propertyInfo.Name))
                        : query.OrderBy(r => EF.Property<object>(r, propertyInfo.Name));
                }
                else
                {
                    query = query.OrderByDescending(r => r.Id);
                }
            }
            else
            {
                query = query.OrderByDescending(r => r.Id);
            }

            return await PagedList<AccessoryMasterDto>.CreateAsync(query, accessoryParams.PageIndex, accessoryParams.PageSize);
        }

        private IQueryable<AccessoryMasterDto> BuildAssetInventoryQuery(AccessoryMasterParam accessoryParams, UserDetailDto user)
        {
            var query = _context.V_AccessoryOrgDeptMapping.Where(r => !r.IsDeleted && r.OrganizationId == _identityContext.OrganizationId);

            if (!string.IsNullOrWhiteSpace(accessoryParams.Name))
                query = query.Where(r => r.Name.Contains(accessoryParams.Name));

            if (!string.IsNullOrWhiteSpace(accessoryParams.Code))
                query = query.Where(r => r.Code.Contains(accessoryParams.Code));

            if (accessoryParams.IsActive)  // Ensure nullable bool is handled correctly
                query = query.Where(r => r.IsActive == accessoryParams.IsActive);


            return query.Select(a => new AccessoryMasterDto()
            {
                Id = a.Id,
                Name = a.Name,
                Code = a.Code,
                MappingId = a.MappingId,
                OrganizationId = a.OrganizationId,
                DepartmentId = a.DepartmentId,
                IsActive = a.IsActive,
                IsRequestable = a.IsRequestable,
                CreatedBy = a.CreatedBy,
                CreatedDate = a.CreatedDate,
                UpdatedBy = a.UpdatedBy,
                UpdatedDate = a.UpdatedDate,
                IsDeleted = a.IsDeleted,
                DeletedBy = a.DeletedBy,
                DeletedDate = a.DeletedDate,                
            });
        }

        public async Task<Response<List<AccessoryMasterDto>>> GetActiveAccessoriesAsync(string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return new Response<List<AccessoryMasterDto>>(null, false, "User not found.");
            }

            // Fetch active, non-deleted accessories mapped to the user's organization and department
            var activeAccessories = await _context.V_AccessoryOrgDeptMapping
                .Where(a => !a.IsDeleted && a.IsActive
                    && a.OrganizationId == user.OrganizationId)
                .OrderBy(a => a.Name)
                .Select(a => new AccessoryMasterDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Code = a.Code,
                    IsActive = a.IsActive,
                    CreatedDate = a.CreatedDate
                })
                .OrderBy(a => a.Name)
                .ToListAsync();

            // Improved message handling using switch expression
            var message = activeAccessories.Count switch
            {
                > 0 => $"Total Accessories Found: {activeAccessories.Count}",
                0 => "No accessories found.",
                _ => throw new NotImplementedException()
            };

            return new Response<List<AccessoryMasterDto>>(activeAccessories, activeAccessories.Any(), message);
        }

        public async Task<Response<List<AccessoryStockSummaryDto>>> GetAvailableStockAsync()
        {
            var accessories = await _context.V_AccessoryInventoryDetails
                 .Where(x =>
                     (x.TotalQuantity - x.UsedQuantity - x.DisposedQuantity) > 0 &&
                     x.OrganizationId == _identityContext.OrganizationId
                 )
                 .GroupBy(x => new { x.AccessoryId, x.Accessory })
                 .OrderBy(g => g.Key.Accessory)
                 .Select(g => new AccessoryStockSummaryDto
                 {
                     Id = g.Key.AccessoryId ?? 0,
                     Name = g.Key.Accessory,
                     TotalQuantity = g.Sum(x => x.TotalQuantity ?? 0),
                     IsRequestable = g.Any(x => x.IsRequestable)
                 })
                 .ToListAsync();
            var message = accessories.Any()
                ? "Available accessories retrieved successfully."
                : "No active accessories found.";

            return new Response<List<AccessoryStockSummaryDto>>(accessories, accessories.Count != 0, message);
        }

        public async Task<Response<List<AccessoryStockSummaryDto>>> GetRequestableAccessoriesAsync()
        {
            var accessories = await _context.V_AccessoryMasterRequestable
                .Where(x => x.OrganizationId == _identityContext.OrganizationId
                            && x.IsRequestable) // optional if you only want stock-backed requestables
                .OrderBy(g => g.Name)
                .Select(g => new AccessoryStockSummaryDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    TotalQuantity = g.AvailableStockQuantity,
                    IsRequestable = g.IsRequestable
                })
                .ToListAsync();

            var message = accessories.Any()
                ? "Requestable accessories retrieved successfully."
                : "No requestable accessories found.";

            return new Response<List<AccessoryStockSummaryDto>>(
                accessories,
                accessories.Any(),
                message
            );
        }

        #endregion

        #region inventory
        public async Task<Response<AccessoryHeaderReq>> CreateInventoryAsync(AccessoryHeaderReq accessoryDto)
        {
            var user = await _utilityService.GetUserByIdAsync(accessoryDto.CreatedBy.ToString());
            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));
            detailsTable.Columns.Add("AccessoryId", typeof(int));
            detailsTable.Columns.Add("BrandId", typeof(int));
            detailsTable.Columns.Add("ModelId", typeof(int));
            detailsTable.Columns.Add("Description", typeof(string));
            detailsTable.Columns.Add("SerialNumber", typeof(string));
            detailsTable.Columns.Add("HsnCode", typeof(string));
            detailsTable.Columns.Add("Qty", typeof(int));
            detailsTable.Columns.Add("Unit", typeof(string));
            detailsTable.Columns.Add("Price", typeof(decimal));
            detailsTable.Columns.Add("Amount", typeof(decimal));

            foreach (var detail in accessoryDto.Details)
            {
                detailsTable.Rows.Add(detail.Id, detail.AccessoryId, detail.BrandId, detail.ModelId, detail.Description,
                    detail.SerialNumber, detail.HsnCode, detail.Qty, detail.Unit, detail.Price, detail.Amount);
            }
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", accessoryDto.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@VendorId", accessoryDto.VendorId);
            queryParameters.Add("@InvoiceNumber", accessoryDto.InvoiceNumber);
            queryParameters.Add("@InvoiceDate", accessoryDto.InvoiceDate);
            queryParameters.Add("@Description", accessoryDto.Remark);
            queryParameters.Add("@CreatedBy", accessoryDto.CreatedBy);
            queryParameters.Add("@OrganizationId", user.OrganizationId);
            queryParameters.Add("@DepartmentId", user.DepartmentId);
            queryParameters.Add("@Details", detailsTable.AsTableValuedParameter("AccessoryInventoryDetailsType"));

            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageAccessoryInventory", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                accessoryDto.Id = queryParameters.Get<int>("Id");
                //if (accessoryDto.Id > 0)
                //{
                //    var accessory = await _context.AccessoryMasters.Where(a => a.Id == accessoryDto.Id).FirstOrDefaultAsync();
                //    await UpsertOrgDeptAccessoryMappingAsync(0, accessoryDto.Id, accessoryDto.CreatedBy);
                //}
            }

            return new Response<AccessoryHeaderReq>(accessoryDto, status == 1, message: message);
        }

        public async Task<Response<List<AccessoryInventoryHeaderView>>> GetActiveAccessoryInventoryAsync(string userId)
        {

            var user = await _utilityService.GetUserByIdAsync(userId);

            var headers = await _context.V_AccessoryInventoryHeaders
                .Where(ah => ah.OrganizationId == user.OrganizationId)
                .Include(ah => ah.AccessoryInventoryDetails)
                .ToListAsync();


            if (headers.Count == 0)
            {
                return new Response<List<AccessoryInventoryHeaderView>>(null, false, "No active accessories found.");
            }

            // Check for active accessories with serial numbers
            bool hasActiveAccessories = headers.Any(h => h.AccessoryInventoryDetails.Any(d => !string.IsNullOrEmpty(d.SerialNumber)));

            return new Response<List<AccessoryInventoryHeaderView>>(headers, true, "Accessory inventory retrieved successfully.");
        }

        public async Task<PagedList<AccessoryInventoryHeaderViewDto>> RetrievePaginatedAccessoryInventoryAsync(AccessoryHeaderParam accessoryParams, string userId)
        {


            var user = await _utilityService.GetUserByIdAsync(userId) ?? throw new ArgumentException("User not found", nameof(userId));

            // Ensure valid pagination parameters
            accessoryParams.PageIndex = Math.Max(accessoryParams.PageIndex, 1);
            accessoryParams.PageSize = Math.Max(accessoryParams.PageSize, 10);

            var query = BuildAccessoryInventoryQuery(accessoryParams, user);

            // Apply dynamic sorting efficiently
            query = ApplySorting(query, accessoryParams.Sort);

            return await PagedList<AccessoryInventoryHeaderViewDto>.CreateAsync(query, accessoryParams.PageIndex, accessoryParams.PageSize);
        }

        private IQueryable<AccessoryInventoryHeaderViewDto> BuildAccessoryInventoryQuery(AccessoryHeaderParam accessoryParams, UserDetailDto user)
        {
            var query = _context.V_AccessoryInventoryHeaders.Where(sm => sm.IsActive == true)
                .Include(a => a.AccessoryInventoryDetails)
                .Where(r => !r.IsDeleted)
                .AsQueryable();



            // Text-based filters (case-insensitive)
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.VendorName, accessoryParams.VendorName);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.SAPCode, accessoryParams.SAPCode);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.ContactPerson, accessoryParams.ContactPerson);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.ContactNumber, accessoryParams.ContactNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.InvoiceNumber, accessoryParams.InvoiceNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.DepartmentName, accessoryParams.DepartmentName);




            if (!user.Roles.Contains("SystemAdmin"))
            {
                query = query.Where(r => r.OrganizationId == user.OrganizationId);
            }
            if (!user.Roles.Contains("Admin") && !user.Roles.Contains("SystemAdmin"))
            {
                query = query.Where(r => r.DepartmentId == user.DepartmentId);
            }

            return query.Select(r => new AccessoryInventoryHeaderViewDto
            {
                Id = r.Id,
                VendorId = r.VendorId,
                VendorName = r.VendorName,
                SAPCode = r.SAPCode,
                ContactPerson = r.ContactPerson,
                ContactNumber = r.ContactNumber,
                InvoiceNumber = r.InvoiceNumber,
                InvoiceDate = r.InvoiceDate,
                DocPath = r.DocPath,
                Remark = r.Remark,
                IsActive = r.IsActive,
                DepartmentId = r.DepartmentId,
                DepartmentName = r.DepartmentName,
                OrganizationId = r.OrganizationId,
                Organization = r.Organization,
                DisplayOrder = r.DisplayOrder,
                CreatedBy = r.CreatedBy,
                CreatedDate = r.CreatedDate,
                UpdatedBy = r.UpdatedBy,
                UpdatedDate = r.UpdatedDate,
                IsDeleted = r.IsDeleted,
                DeletedBy = r.DeletedBy,
                DeletedDate = r.DeletedDate,
                AccessoryInventoryDetails = r.AccessoryInventoryDetails.Select(d => new AccessoryInventoryDetailViewDto
                {
                    Id = d.Id,
                    AccessoryInventoryHeaderId = d.AccessoryInventoryHeaderId,
                    AccessoryId = d.AccessoryId,
                    Accessory = d.Accessory ?? "",
                    BrandId = d.BrandId,
                    Brand = d.Brand ?? "",
                    ModelId = d.ModelId,
                    Model = d.Model ?? "",
                    Description = d.Description ?? "",
                    SerialNumber = d.SerialNumber ?? "",
                    HSNSACCode = d.HSNSACCode ?? "",
                    TotalQuantity = d.TotalQuantity,
                    UsedQuantity = d.UsedQuantity,
                    DisposedQuantity = d.DisposedQuantity,
                    Unit = d.Unit ?? "",
                    Price = d.Price,
                    Remark0 = d.Remark0 ?? "",
                    IsActive = d.IsActive,
                    DisplayOrder = d.DisplayOrder,
                    CreatedBy = d.CreatedBy ?? 0,
                    CreatedDate = d.CreatedDate,
                    UpdatedBy = d.UpdatedBy ?? 0,
                    UpdatedDate = d.UpdatedDate,
                    IsDeleted = d.IsDeleted,
                    DeletedBy = d.DeletedBy ?? 0,
                    DeletedDate = d.DeletedDate
                }).ToList()
            });
        }

        private IQueryable<AccessoryInventoryHeaderViewDto> ApplySorting(IQueryable<AccessoryInventoryHeaderViewDto> query, string? sort)
        {
            if (string.IsNullOrWhiteSpace(sort))
                return query.OrderByDescending(r => r.Id);

            var sortParts = sort.Split(' ');
            var sortColumn = sortParts[0];
            var isDescending = sortParts.Length > 1 &&
                sortParts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

            var propertyInfo = typeof(AccessoryInventoryHeaderView)
                .GetProperty(sortColumn, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

            if (propertyInfo == null)
                return query.OrderByDescending(r => r.Id);

            return isDescending
                ? query.OrderByDescending(r => EF.Property<object>(r, propertyInfo.Name))
                : query.OrderBy(r => EF.Property<object>(r, propertyInfo.Name));
        }

        public async Task<Response<AccessoryHeaderReq>> GetAccessoryInventoryAsync(int inventoryId)
        {
            var header = await _context.AccessoryInventoryHeaders
                .Where(ah => !ah.IsDeleted && ah.Id == inventoryId)
                .Include(ah => ah.AccessoryInventoryDetails)
                .FirstOrDefaultAsync();

            if (header == null)
            {
                return new Response<AccessoryHeaderReq>(null, false, "No accessories found.");
            }

            var response = new AccessoryHeaderReq
            {
                Id = header.Id,
                VendorId = header.VendorId ?? 0,
                InvoiceNumber = header.InvoiceNumber ?? string.Empty,
                InvoiceDate = header.InvoiceDate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd"),
                Remark = header.Remark ?? string.Empty,  // Mapping Remark to Description
                DocPath = header.DocPath ?? string.Empty,
                CreatedBy = header.CreatedBy ?? 0, // This will be ignored in JSON
                Details = header.AccessoryInventoryDetails.Select(d => new AccessoryDetailReq
                {
                    Id = d.Id,
                    AccessoryId = d.AccessoryId,
                    BrandId = d.BrandId ?? 0,
                    ModelId = d.ModelId ?? 0,
                    Description = d.Description ?? string.Empty,
                    SerialNumber = d.SerialNumber ?? string.Empty,
                    HsnCode = d.HSNSACCode ?? string.Empty,
                    Qty = d.Quantity,
                    Unit = d.Unit ?? string.Empty,
                    Price = d.Price,
                    Amount = d.Quantity * d.Price // Calculating Amount
                }).ToList()
            };

            // Check if there are active accessories
            bool hasActiveAccessories = response.Details.Any(d => !string.IsNullOrEmpty(d.SerialNumber));

            return new Response<AccessoryHeaderReq>(response, hasActiveAccessories, "Accessory inventory retrieved successfully.");
        }

        public async Task<Response<string>> UploadAccessoryInventoryDocsAsync(IFormFile file, int assetInvId, string rootPath, string baseUrl)
        {
            if (file == null || file.Length == 0)
                return new Response<string>(null, false, "Invalid file. Please upload a valid document.");

            var accessoryInventory = await _context.AccessoryInventoryHeaders
                .FirstOrDefaultAsync(x => x.Id == assetInvId);

            if (accessoryInventory == null)
                return new Response<string>(null, false, "Accessory inventory not found.");


            // Define directory structure
            string folderPath = Path.Combine(rootPath, "documents", "accessoryInventory", DateTime.Now.Year.ToString(), DateTime.Now.ToString("MMM"));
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
            string fileUrl = $"{baseUrl}documents/accessoryInventory/{DateTime.Now.Year}/{DateTime.Now:MMM}/{fileName}";

            // Save changes
            accessoryInventory.DocPath = fileUrl;
            await _context.SaveChangesAsync();

            return new Response<string>(fileUrl, true, "File uploaded successfully.");

        }

        public async Task<PagedList<AccessoryInventoryDetailExtendedDto>> RetrievePaginatedAccessoryInventoryDetailExtendedAsync(AccessoryDetailExtendedParam accessoryParams, string userId)
        {


            // Validate and get user
            var user = await _utilityService.GetUserByIdAsync(userId)
                ?? throw new ArgumentException("User not found", nameof(userId));

            // Ensure valid pagination parameters
            accessoryParams.PageIndex = Math.Max(accessoryParams.PageIndex, 1);
            accessoryParams.PageSize = Math.Max(accessoryParams.PageSize, 10);

            var query = BuildAccessoryInventoryDetailExtendedQuery(accessoryParams, user);

            // Apply dynamic sorting efficiently
            query = QueryFilterHelper.ApplySorting(query, accessoryParams.Sort);

            return await PagedList<AccessoryInventoryDetailExtendedDto>.CreateAsync(
                query,
                accessoryParams.PageIndex,
                accessoryParams.PageSize);
        }

        private IQueryable<AccessoryInventoryDetailExtendedDto> BuildAccessoryInventoryDetailExtendedQuery(AccessoryDetailExtendedParam accessoryParams, UserDetailDto user)
        {
            var query = _context.V_AccessoryInventoryDetailExtended
                .AsNoTracking()
                .Where(r => !r.IsDeleted);

            // Text-based filters (case-insensitive)
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Accessory, accessoryParams.Accessory);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Brand, accessoryParams.Brand);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Model, accessoryParams.Model);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.SerialNumber, accessoryParams.SerialNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.VendorName, accessoryParams.VendorName);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.SAPCode, accessoryParams.SAPCode);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.ContactPerson, accessoryParams.ContactPerson);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.ContactNumber, accessoryParams.ContactNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.InvoiceNumber, accessoryParams.InvoiceNumber);


            // Numeric ID as string filter
            query = QueryFilterHelper.ApplyIdAsStringFilter(query, r => r.DepartmentId, accessoryParams.DepartmentName);
            query = QueryFilterHelper.ApplyIdAsStringFilter(query, r => r.OrganizationId, accessoryParams.Organization);

            // Boolean filter
            if (accessoryParams.IsActive.HasValue)
                query = query.Where(r => r.IsActive == accessoryParams.IsActive.Value);

            // Role-based access control
            if (!user.Roles.Contains("SystemAdmin"))
                query = query.Where(r => r.OrganizationId == user.OrganizationId);

            if (!user.Roles.Contains("Admin") && !user.Roles.Contains("SystemAdmin"))
                query = query.Where(r => r.DepartmentId == user.DepartmentId);

            // Projection to DTO using AutoMapper
            return _mapper.ProjectTo<AccessoryInventoryDetailExtendedDto>(query);
        }

        public async Task<byte[]> ExportAccessoryInventoryTemplate()
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Accessory");

            // Define headers
            string[] columnHeaders = [
                "Vendor Name", "Vendor Code","Invoice Number", "Purchase Date", "Accessory Name", "Make", "Model",
                "Description", "Serial Number", "HSN/SAC Code", "Quantity", "Unit", "Price", "Remark"
                ];

            // Write headers
            for (int i = 0; i < columnHeaders.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = columnHeaders[i];
            }

            // Style headers
            using (var headerRange = worksheet.Cells[1, 1, 1, columnHeaders.Length])
            {
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Font.Color.SetColor(System.Drawing.Color.White);
                headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 112, 192));
                headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                headerRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                headerRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                headerRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                headerRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            }

            // Dummy data (14 columns)
            string[][] sampleRows =
            [
                ["ABC Corp", "V800001257", "INV-001", "10-06-2025", "Mouse", "HP", "MDL-XYZ", "Wireless Mouse", "SN123456", "8471", "5", "Piece", "500", "For office use"],
                ["XYZ Pvt Ltd", "V800001256", "INV-002", "10-06-2025", "Keyboard", "HP", "MDL-XYZ", "Mechanical Keyboard", "SN987654", "8471", "3", "Piece", "1200", "Spare"]
            ];

            for (int row = 0; row < sampleRows.Length; row++)
            {
                for (int col = 0; col < sampleRows[row].Length; col++)
                {
                    worksheet.Cells[row + 2, col + 1].Value = sampleRows[row][col];
                }
            }

            // Apply dropdowns and validations
            await ApplyAccessoryTemplateDropdownsAsync(worksheet, package.Workbook);

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }

        private async Task ApplyAccessoryTemplateDropdownsAsync(ExcelWorksheet dataSheet, ExcelWorkbook workbook)
        {
            const string listSheetName = "Lists";
            var listSheet = workbook.Worksheets.FirstOrDefault(ws => ws.Name == listSheetName)
                            ?? workbook.Worksheets.Add(listSheetName);
            listSheet.Hidden = eWorkSheetHidden.VeryHidden;
            listSheet.Cells.Clear();

            int validationColumnIndex = 1;

            // Dropdown 1: Vendor Name (Column A)
            var vendorNames = await _context.VendorMasters
                .Where(x => !x.IsDeleted && !string.IsNullOrWhiteSpace(x.Name))
                .Select(x => x.Name.Trim())
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();

            ExcelHelper.AddDropdownList(listSheet, dataSheet, "Vendors", vendorNames, "A2:A1000", validationColumnIndex++);
            var sapCodes = await _context.VendorMasters
                .Where(x => !x.IsDeleted && !string.IsNullOrWhiteSpace(x.Name))
                .Select(x => x.SAPCode.Trim())
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();

            ExcelHelper.AddDropdownList(listSheet, dataSheet, "SAPCode", sapCodes, "B2:B1000", validationColumnIndex++);

            // Dropdown 2: Accessory Name (Column D)
            var accessoryNames = await _context.AccessoryMasters
                .Where(x => !x.IsDeleted && !string.IsNullOrWhiteSpace(x.Name))
                .Select(x => x.Name.Trim())
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();

            ExcelHelper.AddDropdownList(listSheet, dataSheet, "Accessories", accessoryNames, "E2:E1000", validationColumnIndex++);

            // Dropdown 3: Brand/Make (Column E)
            var brandNames = await _context.BrandMasters
                .Where(x => !x.IsDeleted && !string.IsNullOrWhiteSpace(x.Name))
                .Select(x => x.Name.Trim())
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();

            ExcelHelper.AddDropdownList(listSheet, dataSheet, "Make", brandNames, "F2:F1000", validationColumnIndex++);

            // Dropdown 4: Model (Column F)
            var modelNames = await _context.ModelMasters
                .Where(x => !x.IsDeleted && !string.IsNullOrWhiteSpace(x.Model))
                .Select(x => x.Model.Trim())
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();

            ExcelHelper.AddDropdownList(listSheet, dataSheet, "Models", modelNames, "G2:G1000", validationColumnIndex++);
        }


        public async Task<Response<object>> ValidateAccessoryExcelAndDumpAsync(Stream fileStream, string userId)
        {
            if (fileStream == null || fileStream.Length == 0)
                return new Response<object>(null, false, "No file uploaded. Please select a valid Excel file.");

            var user = await _utilityService.GetUserByIdAsync(userId).ConfigureAwait(false);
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

            if (!int.TryParse(userId, out var createdBy)) createdBy = 0;

            foreach (DataRow row in assetData.Rows)
            {
                row["CreatedBy"] = createdBy;
                row["OrganizationId"] = user.OrganizationId;
                row["DepartmentId"] = user.DepartmentId;
            }

            ExcelHelper.NormalizeColumnNames(assetData);

            var (rowsInserted, requestId) = await _bulkInsertUtility
                .InsertBulkAssetInventoriesAsync(assetData, "AccessoryInventoryImports", batchSize: 10000)
                .ConfigureAwait(false);

            if (rowsInserted == 0)
                return new Response<object>(null, false, "Validation failed. No records could be staged for import.");

            var invalidEntries = await CheckInvalidAccessoryEntriesAsync(requestId.ToString()).ConfigureAwait(false);

            if (invalidEntries.Count != 0)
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

        public async Task<List<InvalidAssetEntryDto>> CheckInvalidAccessoryEntriesAsync(string requestNumber)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RequestNumber", requestNumber, DbType.String);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var result = await connection.QueryAsync<InvalidAssetEntryDto>(
                "SP_CheckInvalidAccessoriesEntries",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            return [.. result];
        }

        public async Task<Response<string>> ImportAccessoriesAsync(string requestNumber)
        {

            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString()).ConfigureAwait(false);
            if (user == null)
                return new Response<string>(null, false, "User not found.");


            // Populate required columns
            int createdBy = int.TryParse(_identityContext.UserId.ToString(), out var parsedUserId) ? parsedUserId : 0;

            // Execute stored procedure for further processing
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RequestNumber", requestNumber, DbType.String);
            queryParameters.Add("@OrganizationId", user.OrganizationId, DbType.Int32);
            queryParameters.Add("@CreatedBy", createdBy, DbType.Int32);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);


            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);
            await connection.ExecuteAsync("SP_ImportAccessories", queryParameters, commandType: CommandType.StoredProcedure)
                            .ConfigureAwait(false);


            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");
            return new Response<string>(null, status == 1, message);

        }

        public async Task<byte[]> ExcelExportAsync(AccessoryDetailExtendedParam inventoryParams, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId)
                ?? throw new ArgumentException("Invalid user ID", nameof(userId));

            var query = BuildAccessoryInventoryDetailExtendedQuery(inventoryParams, user)
                .OrderByDescending(r => r.Id);

            var records = await query.ToListAsync();
            var exportData = _mapper.Map<List<ExcelAccessorytInventoryDto>>(records);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Asset Inventory");

            string[] headers = {
    "Accessory", "Brand", "Model", "Serial No", "Vendor", "SAP Code",
    "Invoice Number","Invoice Date","Amount" , "Total Quantity", "Available Quantity",
    "Used Quantity", "Disposed Quantity", "Description", "Created Date"
};

            // ✅ Set header row
            for (int col = 0; col < headers.Length; col++)
            {
                var cell = worksheet.Cells[1, col + 1];
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // ✅ Fill data rows
            for (int row = 0; row < exportData.Count; row++)
            {
                var item = exportData[row];
                int excelRow = row + 2;

                worksheet.Cells[excelRow, 1].Value = item.Accessory;
                worksheet.Cells[excelRow, 2].Value = item.Brand;
                worksheet.Cells[excelRow, 3].Value = item.Model;
                worksheet.Cells[excelRow, 4].Value = item.SerialNumber;
                worksheet.Cells[excelRow, 5].Value = item.VendorName;
                worksheet.Cells[excelRow, 6].Value = item.SAPCode;
                worksheet.Cells[excelRow, 7].Value = item.InvoiceNumber;
                worksheet.Cells[excelRow, 8].Value = item.InvoiceDate?.ToString("dd-MM-yyyy");
                worksheet.Cells[excelRow, 9].Value = item.Price;
                worksheet.Cells[excelRow, 10].Value = item.TotalQuantity;
                worksheet.Cells[excelRow, 11].Value = item.TotalQuantity - item.UsedQuantity - item.DisposedQuantity; // Available
                worksheet.Cells[excelRow, 12].Value = item.UsedQuantity;
                worksheet.Cells[excelRow, 13].Value = item.DisposedQuantity;
                worksheet.Cells[excelRow, 14].Value = item.Remark;
                worksheet.Cells[excelRow, 15].Value = item.CreatedDate?.ToString("dd-MM-yyyy");
            }

            if (worksheet.Dimension != null)
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // ✅ Add table formatting if data exists
            if (exportData.Count > 0)
            {
                var totalRows = exportData.Count + 1; // Including header
                string lastColumnLetter = GetExcelColumnLetter(headers.Length);
                string tableRange = $"A1:{lastColumnLetter}{totalRows}";

                var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "AccessoryInventoryTable");
                table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
                table.ShowFilter = true;
            }

            return package.GetAsByteArray();
        }

        private static string GetExcelColumnLetter(int colIndex)
        {
            const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string result = string.Empty;

            while (colIndex > 0)
            {
                int mod = (colIndex - 1) % 26;
                result = letters[mod] + result;
                colIndex = (colIndex - mod) / 26;
            }

            return result;
        }

        public async Task<Response<object>> DeleteAccessoryInventoryAsync(int id)
        {
            var inventory = await _context.AccessoryInventoryHeaders.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (inventory == null)
            {
                return new Response<object>(null, false, message: "No inventory found.");
            }
            inventory.IsActive = false;
            inventory.IsDeleted = true;
            inventory.DeletedBy = _identityContext.UserId;
            inventory.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<object>(null, true, message: "inventory deleted successfully.");
        }

        #endregion


        #region inventory for Allocation
        public async Task<Response<List<AvailableAccessoriesDto>>> GetAvailableAccessoriesForAllocationAsync(string userId)
        {
            try
            {
                // Validate and get user
                var user = await _utilityService.GetUserByIdAsync(userId)
                    ?? throw new ArgumentException("User not found", nameof(userId));
                var queryParameters = new DynamicParameters();
                queryParameters.Add("@UserId", userId);
                queryParameters.Add("@OrganizationId", user.OrganizationId);
                queryParameters.Add("@DepartmentId", user.DepartmentId);

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();

                var results = await connection.QueryAsync<AvailableAccessoriesDto>(
                    "SP_GetAvailableAccessoriesForAllocation",
                    queryParameters,
                    commandType: CommandType.StoredProcedure
                );

                var accessoryList = results.AsList(); // More efficient than ToList()

                return new Response<List<AvailableAccessoriesDto>>(
                    accessoryList,
                    accessoryList.Count > 0, // More explicit than Any()
                    "Data fetched successfully"
                );
            }
            catch (SqlException ex)
            {
                // Log the exception (assuming you have a logger)
                _logger.LogError(ex, "Database error occurred while fetching accessories for UserId: {UserId}", userId);
                return new Response<List<AvailableAccessoriesDto>>(
                    new List<AvailableAccessoriesDto>(),
                    false,
                    $"Database error: {ex.Message}"
                );
            }
            catch (Exception ex)
            {
                // Log unexpected errors
                _logger.LogError(ex, "Unexpected error occurred while fetching accessories for UserId: {UserId}", userId);
                return new Response<List<AvailableAccessoriesDto>>(
                    new List<AvailableAccessoriesDto>(),
                    false,
                    "An unexpected error occurred"
                );
            }
        }



        #endregion

        #region inventory Reports

        private DataTable ToDataTable(DbDataReader reader)
        {
            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }



        private async Task<DataTable> GetAllocatedAccessorySummary()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            using var reader = await connection.ExecuteReaderAsync(
                "SP_GetAllocatedAccessorySummary",
                new { OrganizationId = _identityContext.OrganizationId },
                commandType: CommandType.StoredProcedure);

            return ToDataTable(reader);
        }


        private async Task<DataTable> GetAccessoryDepartmentWiseSummaryAsync()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            using var reader = await connection.ExecuteReaderAsync(
                "SP_GetAccessoryDepartmentWiseSummary",
                new { OrganizationId = _identityContext.OrganizationId },
                commandType: CommandType.StoredProcedure);

            return ToDataTable(reader);
        }

        private void StyleHeader(ExcelRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Font.Color.SetColor(System.Drawing.Color.White);
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 112, 192)); // Blue
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
        }

        public async Task<byte[]> GetAllocatedAccessorySummaryReport()
        {
            // 1️⃣ Get both DataTables
            DataTable departmentWise = await GetAccessoryDepartmentWiseSummaryAsync();
            DataTable allocatedWise = await GetAllocatedAccessorySummary();

            using var package = new ExcelPackage();

           
            // ------------------------------
            // 3️⃣ Sheet 2 → Allocated Summary
            // ------------------------------
            var wsAlloc = package.Workbook.Worksheets.Add("Allocated Summary");

            // Header
            for (int col = 0; col < allocatedWise.Columns.Count; col++)
            {
                var cell = wsAlloc.Cells[1, col + 1];
                cell.Value = allocatedWise.Columns[col].ColumnName;
                StyleHeader(cell);
            }

            // Data
            for (int row = 0; row < allocatedWise.Rows.Count; row++)
            {
                for (int col = 0; col < allocatedWise.Columns.Count; col++)
                {
                    wsAlloc.Cells[row + 2, col + 1].Value = allocatedWise.Rows[row][col];
                }
            }

            wsAlloc.Cells[wsAlloc.Dimension.Address].AutoFitColumns();
            // ------------------------------
            //2️⃣ Sheet 1 → Department Wise
            // ------------------------------
            var wsDept = package.Workbook.Worksheets.Add("Department Wise");

            // Header
            for (int col = 0; col < departmentWise.Columns.Count; col++)
            {
                var cell = wsDept.Cells[1, col + 1];
                cell.Value = departmentWise.Columns[col].ColumnName;
                StyleHeader(cell);
            }


            // Data
            for (int row = 0; row < departmentWise.Rows.Count; row++)
            {
                for (int col = 0; col < departmentWise.Columns.Count; col++)
                {
                    wsDept.Cells[row + 2, col + 1].Value = departmentWise.Rows[row][col];
                }
            }

            wsDept.Cells[wsDept.Dimension.Address].AutoFitColumns();


            return package.GetAsByteArray();
        }



        #endregion

        public async Task<Response<AccessoryMasterDto>> UpdateAccessoryRequestableStatusAsync(int id)
        {
            var accessory = await _context.AccessoryMasters
                .Where(a => a.Id == id && !a.IsDeleted)
                .FirstOrDefaultAsync();

            if (accessory == null)
            {
                return new Response<AccessoryMasterDto>(
                    null,
                    false,
                    message: "Accessory not found."
                );
            }

            accessory.IsRequestable = !accessory.IsRequestable;
            accessory.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var accessoryDto = new AccessoryMasterDto
            {
                Id = accessory.Id,
                Name = accessory.Name,
                Code = accessory.Code,
                IsRequestable = accessory.IsRequestable
            };

            return new Response<AccessoryMasterDto>(
                accessoryDto,
                true,
                message: "Requestable status updated successfully."
            );
        }

    }
}
