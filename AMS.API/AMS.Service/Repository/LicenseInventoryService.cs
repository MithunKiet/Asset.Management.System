using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Exports;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.Request.Datacard;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.Accessory;
using AMS.Model.Entities.Dto;
using AMS.Model.Entities.Views;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AutoMapper;
using Dapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using OfficeOpenXml.Table;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository
{
    public class LicenseInventoryService(ApplicationDbContext context, ILogger<LicenseInventoryService> logger, IMapper mapper, IConfiguration config, UtilityService utilityService, IdentityContextDto identityContext,
        BulkInsertUtility bulkInsertUtility) : ILicenseInventoryService
    {

        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly BulkInsertUtility _bulkInsertUtility = bulkInsertUtility;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly ILogger<LicenseInventoryService> _logger = logger;



        public async Task<Response<LicenceInventoryDto>> CreateLicenseInventoryAsync(LicenceInventoryDto software, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);
            string message = string.Empty;
            var status = 0;

            software.OrganizationId = user.OrganizationId;

            // -------------------- NEW: build licenceList based on SoftwareTypeId --------------------
            var licenceList = new List<LicenceInventoryDto>();

            if (software.SoftwareTypeId == 1)
            {
                // one DB row per quantity
                var qty = software.Quantity ?? 0;
                if (qty <= 0) qty = 1;

                for (int i = 0; i < qty; i++)
                {
                    var copy = new LicenceInventoryDto
                    {
                        // base fields
                        SoftwareModelId = software.SoftwareModelId,
                        Quantity = 1,  // each row represents a single unit
                        PurchaseDate = software.PurchaseDate,
                        InvoiceDate = software.InvoiceDate,
                        VendorId = software.VendorId,
                        LicenceTypeId = software.LicenceTypeId,
                        FromDate = software.FromDate,
                        ToDate = software.ToDate,
                        RenewalDate = software.RenewalDate,
                        Cost = software.Cost, // we’ll split cost later using perRowCost
                        InvoiceNumber = software.InvoiceNumber,
                        IsAssigned = software.IsAssigned,
                        DepartmentId = software.DepartmentId,
                        OrganizationId = user.OrganizationId,
                        Remark = software.Remark,
                        AboutSoftware = software.AboutSoftware,
                        LicenceNumber = software.LicenceNumber,
                        OasCode = software.OasCode,
                        SapCode = software.SapCode,
                        SoftwareCode = software.SoftwareCode,
                        StatusId = software.StatusId,
                        IsActive = software.IsActive,
                        DisplayOrder = software.DisplayOrder,
                        CreatedBy = user.Id,
                        UpdatedBy = software.CreatedBy,

                        // try to take per-row key if provided; else fall back to parent key
                        LicenseKey = (software.SoftwareLicenseDataDto != null && i < software.SoftwareLicenseDataDto.Count)
                                     ? software.SoftwareLicenseDataDto[i].LicenseKey
                                     : software.LicenseKey,

                        // file/meta
                        DocPath = software.DocPath,
                        FileOriginalName = software.FileOriginalName,
                        FileStoredName = software.FileStoredName,
                        FileSizeBytes = software.FileSizeBytes,
                        FileContentType = software.FileContentType
                    };

                    licenceList.Add(copy);
                }
            }
            else
            {
                // SoftwareTypeId = 2 (or default): keep existing behavior
                licenceList.Add(software);

                if (software.SoftwareLicenseDataDto != null && software.SoftwareLicenseDataDto.Any())
                {
                    foreach (var item in software.SoftwareLicenseDataDto)
                    {
                        var copy = new LicenceInventoryDto
                        {
                            SoftwareModelId = item.SoftwareModelId ?? software.SoftwareModelId,
                            Quantity = software.Quantity,
                            PurchaseDate = software.PurchaseDate,
                            InvoiceDate = software.InvoiceDate,
                            VendorId = software.VendorId,
                            LicenceTypeId = software.LicenceTypeId,
                            FromDate = software.FromDate,
                            ToDate = software.ToDate,
                            RenewalDate = software.RenewalDate,
                            Cost = software.Cost,
                            InvoiceNumber = software.InvoiceNumber,
                            IsAssigned = software.IsAssigned,
                            DepartmentId = software.DepartmentId,
                            OrganizationId = user.OrganizationId,
                            Remark = software.Remark,
                            AboutSoftware = software.AboutSoftware,
                            LicenceNumber = software.LicenceNumber,
                            OasCode = software.OasCode,
                            SapCode = software.SapCode,
                            SoftwareCode = software.SoftwareCode,
                            StatusId = software.StatusId,
                            IsActive = software.IsActive,
                            DisplayOrder = software.DisplayOrder,
                            CreatedBy = user.Id,
                            UpdatedBy = software.CreatedBy,
                            LicenseKey = item.LicenseKey,
                            DocPath = software.DocPath,
                            FileOriginalName = software.FileOriginalName,
                            FileStoredName = software.FileStoredName,
                            FileSizeBytes = software.FileSizeBytes,
                            FileContentType = software.FileContentType
                        };
                        licenceList.Add(copy);
                    }
                }
            }
            // -------------------- /NEW --------------------

            // cost per row based on how many rows we will insert
            var totalRows = licenceList.Count;
            decimal perRowCost = 0;
            if (totalRows > 0 && software.Cost > 0)
            {
                perRowCost = Math.Round(software.Cost / totalRows, 2);
            }

            // build TVP (unchanged)
            var table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("SoftwareModelId", typeof(int));
            table.Columns.Add("Quantity", typeof(int));
            table.Columns.Add("PurchaseDate", typeof(DateTime));
            table.Columns.Add("InvoiceDate", typeof(DateTime));
            table.Columns.Add("VendorId", typeof(int));
            table.Columns.Add("LicenceTypeId", typeof(int));
            table.Columns.Add("FromDate", typeof(DateTime));
            table.Columns.Add("ToDate", typeof(DateTime));
            table.Columns.Add("RenewalDate", typeof(DateTime));
            table.Columns.Add("Cost", typeof(decimal));
            table.Columns.Add("InvoiceNumber", typeof(string));
            table.Columns.Add("IsAssigned", typeof(bool));
            table.Columns.Add("DepartmentId", typeof(int));
            table.Columns.Add("OrganizationId", typeof(int));
            table.Columns.Add("Remark", typeof(string));
            table.Columns.Add("AboutSoftware", typeof(string));
            table.Columns.Add("LicenseNumber", typeof(string));
            table.Columns.Add("OasCode", typeof(string));
            table.Columns.Add("SapCode", typeof(string));
            table.Columns.Add("SoftwareCode", typeof(string));
            table.Columns.Add("StatusId", typeof(int));
            table.Columns.Add("IsActive", typeof(bool));
            table.Columns.Add("DisplayOrder", typeof(int));
            table.Columns.Add("CreatedBy", typeof(int));
            table.Columns.Add("UpdatedBy", typeof(int));
            table.Columns.Add("LicenseKey", typeof(string));
            table.Columns.Add("DocPath", typeof(string));
            table.Columns.Add("FileOriginalName", typeof(string));
            table.Columns.Add("FileStoredName", typeof(string));
            table.Columns.Add("FileSizeBytes", typeof(long));
            table.Columns.Add("FileContentType", typeof(string));

            foreach (var item in licenceList)
            {
                bool isUpdate = item.Id > 0;
                object createdBy = isUpdate ? (object)DBNull.Value : user.Id;
                object updatedBy = isUpdate ? (object)user.Id : DBNull.Value;
                object fromDateValue = isUpdate ? DateTime.Now : (object?)item.FromDate ?? DBNull.Value;

                table.Rows.Add(
                    isUpdate ? item.Id : (object)DBNull.Value,
                    item.SoftwareModelId,
                    1,  // keep 1 per row
                    (object?)item.PurchaseDate ?? DBNull.Value,
                    (object?)item.InvoiceDate ?? DBNull.Value,
                    item.VendorId,
                    (object?)item.LicenceTypeId ?? DBNull.Value,
                    fromDateValue,
                    (object?)item.ToDate ?? DBNull.Value,
                    (object?)item.RenewalDate ?? DBNull.Value,
                    perRowCost, // split cost evenly per row
                    item.InvoiceNumber ?? (object)DBNull.Value,
                    item.IsAssigned,
                    (object?)item.DepartmentId ?? DBNull.Value,
                    (object?)item.OrganizationId ?? DBNull.Value,
                    item.Remark ?? (object)DBNull.Value,
                    item.AboutSoftware ?? (object)DBNull.Value,
                    item.LicenceNumber ?? (object)DBNull.Value,
                    item.OasCode ?? (object)DBNull.Value,
                    item.SapCode ?? (object)DBNull.Value,
                    item.SoftwareCode ?? (object)DBNull.Value,
                    item.StatusId,
                    item.IsActive,
                    item.DisplayOrder,
                    createdBy,
                    updatedBy,
                    item.LicenseKey ?? (object)DBNull.Value,
                    item.DocPath ?? (object)DBNull.Value,
                    item.FileOriginalName ?? (object)DBNull.Value,
                    item.FileStoredName ?? (object)DBNull.Value,
                    (object?)item.FileSizeBytes ?? DBNull.Value,
                    item.FileContentType ?? (object)DBNull.Value
                );
            }

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LicenceList", table.AsTableValuedParameter("dbo.LicenceInventoryListType"));
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    await connection.ExecuteAsync("SP_ManageLicenceInventory_Bulk", queryParameters, commandType: CommandType.StoredProcedure);
                    status = queryParameters.Get<int>("@Status");
                    message = queryParameters.Get<string>("@Message");
                    return new Response<LicenceInventoryDto>(software, status == 1, message: message);
                }
                catch (Exception)
                {
                    return new Response<LicenceInventoryDto>(software, status == 0, message: message);
                }
            }
        }

        public async Task<Response<SoftwareMasterDto>> CreateLicenseMasterAsync(SoftwareMasterDto softwareMasterDto, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", softwareMasterDto.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", softwareMasterDto.SoftwareName);
            queryParameters.Add("@Version", softwareMasterDto.Version);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                //var results = await connection.ExecuteAsync(sql: "SP_SoftwareMaster", param: queryParameters, commandType: CommandType.StoredProcedure);
                var results = await connection.ExecuteAsync(sql: "SP_SoftwareMaster", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                softwareMasterDto.Id = queryParameters.Get<int>("Id");
            }
            return new Response<SoftwareMasterDto>(softwareMasterDto, status == 1, message: message);
        }


        public async Task<byte[]> ExcelExportAsync(SoftwareInventoriesParams softwareParams, string userId)
        {
            try
            {
                var user = await _utilityService.GetUserByIdAsync(userId);
                var query = BuildSoftwareLicenseQuery(softwareParams, user);
                query = query.OrderByDescending(r => r.Id); // Default sorting

                var assets = await query.ToListAsync();
                var viewAssetInventories = _mapper.Map<List<ExcelSoftwareDto>>(assets);

                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("Software Detail");

                // ✅ Define headers explicitly to maintain order
                string[] headers = {
        "Software Status","Software Name","Vendor Name", "Invoice Number", "Department Name",  "OAS Code","SAP Code",
        "Purchase Cost",  "Purchase Date", "Invoice Date", "From Date",
        "To Date (Expiry Date)", "Remark", "Current User", "Serial Number", "Email","Branch","Location",
        "Department","Date of Issue","Previous User","License Type"
    };

                // ✅ Insert headers
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                    worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                    worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                    worksheet.Cells[1, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                // ✅ Insert data manually to ensure correct column order
                int row = 2;
                foreach (var item in viewAssetInventories)
                {
                    worksheet.Cells[row, 1].Value = item.SoftwareStatus;
                    //worksheet.Cells[row, 2].Value = item.Status;
                    worksheet.Cells[row, 2].Value = item.SoftwareName;
                    worksheet.Cells[row, 3].Value = item.VendorName;
                    worksheet.Cells[row, 4].Value = item.InvoiceNumber;
                    worksheet.Cells[row, 5].Value = item.DepartmentName;
                    worksheet.Cells[row, 6].Value = item.OASCode;
                    worksheet.Cells[row, 7].Value = item.SAPCode;
                    worksheet.Cells[row, 8].Value = item.Cost;
                    worksheet.Cells[row, 9].Value = item.PurchaseDate.ToString("dd-MM-yyyy");
                    worksheet.Cells[row, 10].Value = item.InvoiceDate.ToString("dd-MM-yyyy");
                    worksheet.Cells[row, 11].Value = item.FromDate.ToString("dd-MM-yyyy");
                    worksheet.Cells[row, 12].Value = item.ToDate.ToString("dd-MM-yyyy");
                    worksheet.Cells[row, 13].Value = item.Remark;
                    worksheet.Cells[row, 14].Value = item.LastAssignedUser;
                    worksheet.Cells[row, 15].Value = item.SerialNumber;
                    worksheet.Cells[row, 16].Value = item.Email;
                    worksheet.Cells[row, 17].Value = item.Branch;
                    worksheet.Cells[row, 18].Value = item.Location;
                    worksheet.Cells[row, 19].Value = item.Department;
                    //worksheet.Cells[row, 20].Value = item.AssetCondition;
                    worksheet.Cells[row, 20].Value = item.AllocatedDate.ToString("dd-MM-yyyy");
                    worksheet.Cells[row, 21].Value = item.PreviouslyUser;
                    worksheet.Cells[row, 22].Value = item.LicenceType;

                    row++;
                }


                if (worksheet.Dimension != null)
                {
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                }

                // ✅ Format Date and Number Columns
                // Autofit and table format
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                string tableRange = $"A1:T{row - 1}";
                if (viewAssetInventories.Any())
                {
                    var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "SoftwareTable");
                    table.TableStyle = TableStyles.Light8;
                    table.ShowFilter = true;
                }

                return package.GetAsByteArray();
            }

            catch (Exception ex)
            {
                // Log or throw custom error
                throw new Exception("Excel export failed: " + ex.Message, ex);
            }
        }


        public async Task<Response<string>> FatchDepartmentLicenseCodeAsync(int softwareId, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return new Response<string>(null, false, "User not found.");
            }

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@OrganizationId", user.OrganizationId);
            queryParameters.Add("@DepartmentId", user.DepartmentId);
            queryParameters.Add("@LicenceId", softwareId);
            queryParameters.Add("@DepartmentLicenceCode", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            await connection.ExecuteAsync("SP_GetDepartmentLicenceCode", queryParameters, commandType: CommandType.StoredProcedure);

            var departmentLicenceCode = queryParameters.Get<string>("@DepartmentLicenceCode");

            bool isSuccess = !string.IsNullOrEmpty(departmentLicenceCode);
            return new Response<string>(departmentLicenceCode, isSuccess, isSuccess ? "Success" : "No licence code found.");


        }

        public async Task<Response<ViewSoftwareInventoriesDto>> GetLicenseInventoryByIdAsync(int id)
        {
            try
            {
                // Fetch license by ID
                var licenseDb = await _context.V_SoftwareInventory
                                              .FirstOrDefaultAsync(a => a.Id == id);

                // Map to DTO (handles null case properly)
                var license = _mapper.Map<ViewSoftwareInventoriesDto>(licenseDb);

                // Prepare response message
                var message = license != null ? "Licence found." : "No licence found.";

                return new Response<ViewSoftwareInventoriesDto>(license, license != null, message);
            }
            catch (Exception ex)
            {
                // You might also want to log ex here
                return new Response<ViewSoftwareInventoriesDto>(
                    null,
                    false,
                    $"An error occurred while fetching licence: {ex.Message}"
                );
            }
        }


        public async Task<Response<List<SoftwareMasterDto>>> GetLicenseMasterAsync()
        {

            var softwares = await (from b in _context.SoftwareMasters
                                   where !b.IsDeleted
                                   select new SoftwareMasterDto
                                   {
                                       Id = b.Id,
                                       SoftwareName = b.Name,
                                       Version = b.Version,
                                       IsActive = b.IsActive,
                                       DisplayOrder = b.DisplayOrder
                                   }).ToListAsync();

            var message = softwares.Count != 0 ? $"Number of licence(s) found: {softwares.Count}" : "No licence found.";
            return new Response<List<SoftwareMasterDto>>(softwares, softwares.Count != 0, message: message);

        }

        public async Task<PagedList<ViewSoftwareInventoriesDto>> RetrievePaginatedLicenseInventoriesAsync(SoftwareInventoriesParams softwareParams, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);

            // Ensure valid pagination parameters
            softwareParams.PageIndex = Math.Max(softwareParams.PageIndex, 1);
            softwareParams.PageSize = Math.Max(softwareParams.PageSize, 10);

            int pageIndex = Math.Max(softwareParams.PageIndex, 1);
            int pageSize = Math.Max(softwareParams.PageSize, 10);

            //Construct the base query with filters applied
            var query = BuildSoftwareLicenseQuery(softwareParams, user);
            // Apply sorting dynamically
            if (!string.IsNullOrWhiteSpace(softwareParams.Sort))
            {
                bool isDescending = softwareParams.Sort.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
                string sortColumn = softwareParams.Sort.Split(' ')[0].ToLower();

                var propertyInfo = typeof(ViewDatacardInventoryDto).GetProperty(sortColumn, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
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
            var viewAssetInventories = _mapper.ProjectTo<ViewSoftwareInventoriesDto>(query);
            // Return paginated result
            return await PagedList<ViewSoftwareInventoriesDto>.CreateAsync(viewAssetInventories, softwareParams.PageIndex, softwareParams.PageSize);

        }

        private IQueryable<ViewSoftwareInventoriesDto> BuildSoftwareLicenseQuery(SoftwareInventoriesParams inventoryParams, UserDetailDto user)
        {
            var query = _context.V_SoftwareInventory
                .Where(r => !r.IsDeleted)
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.SoftwareName) || (r.SoftwareName != null && r.SoftwareName.Contains(inventoryParams.SoftwareName)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.VendorName) || r.VendorName.ToString().Contains(inventoryParams.VendorName))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.InvoiceNumber) || (r.InvoiceNumber != null && r.InvoiceNumber.Contains(inventoryParams.InvoiceNumber)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.DepartmentName) || (r.DepartmentName != null && r.DepartmentName.Contains(inventoryParams.DepartmentName)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Department) || (r.Department != null && r.Department.Contains(inventoryParams.Department)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.SoftwareStatus) || (r.SoftwareStatus != null && r.SoftwareStatus.Contains(inventoryParams.SoftwareStatus)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.OrganizationName) || (r.OrganizationName != null && r.OrganizationName.Contains(inventoryParams.OrganizationName)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.OasCode) || r.OasCode.ToString().Contains(inventoryParams.OasCode))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.WorkdayId) || (r.WorkdayId != null && r.WorkdayId.Contains(inventoryParams.WorkdayId)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.EmployeeCode) || (r.EmployeeCode != null && r.EmployeeCode.Contains(inventoryParams.EmployeeCode)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.LastAssignedUser) || (r.LastAssignedUser != null && r.LastAssignedUser.Contains(inventoryParams.LastAssignedUser)))
                .Where(r => !inventoryParams.Cost.HasValue || r.Cost == inventoryParams.Cost)
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Email) || (r.Email != null && r.Email.Contains(inventoryParams.Email)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.HRPosition) || (r.HRPosition != null && r.HRPosition.Contains(inventoryParams.HRPosition)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.SerialNumber) || (r.SerialNumber != null && r.SerialNumber.Contains(inventoryParams.SerialNumber)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.ContactNumber) || (r.ContactNumber != null && r.ContactNumber.Contains(inventoryParams.ContactNumber)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.PreviouslyUser) || (r.PreviouslyUser != null && r.PreviouslyUser.Contains(inventoryParams.PreviouslyUser)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.ReturnedToUser) || (r.ReturnedToUser != null && r.ReturnedToUser.Contains(inventoryParams.ReturnedToUser)))
                .Where(r => !inventoryParams.ReturnedDate.HasValue || r.ReturnedDate == inventoryParams.ReturnedDate)
                .Where(r => !inventoryParams.InvoiceDate.HasValue || r.InvoiceDate == inventoryParams.InvoiceDate)
                .Where(r => !inventoryParams.PurchaseDate.HasValue || r.PurchaseDate == inventoryParams.PurchaseDate)
                .Where(r => !inventoryParams.FromDate.HasValue || r.FromDate == inventoryParams.FromDate)
                .Where(r => !inventoryParams.ToDate.HasValue || r.ToDate == inventoryParams.ToDate)
                //.Where(r => string.IsNullOrWhiteSpace(inventoryParams.IsActiveStatus) || (r.IsActiveStatus != null && r.IsActiveStatus.Contains(inventoryParams.IsActiveStatus)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Branch) || (r.Branch != null && r.Branch.Contains(inventoryParams.Branch))) // ✅ fixed field
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Location) || (r.Location != null && r.Location.Contains(inventoryParams.Location))) // ✅ fixed field
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.DocPath) || (r.DocPath != null && r.DocPath.Contains(inventoryParams.DocPath))); // ✅ fixed field

            if (!user.Roles.Contains("SystemAdmin"))
            {
                query = query.Where(r => r.OrganizationId == user.OrganizationId);
            }

            if (!user.Roles.Contains("Admin") && !user.Roles.Contains("SystemAdmin"))
            {
                //query = query.Where(r => r.DepartmentId == user.DepartmentId);
                query = query.Where(r => r.OrganizationId == user.OrganizationId);
            }

            return query;
        }


        public async Task<Response<string>> UploadswInvetDocsAsync(IFormFile file, int swInventoryId, string rootPath, string baseUrl)
        {
            if (file == null || file.Length == 0)
                return new Response<string>(null, false, "Invalid file. Please upload a valid document.");

            var swInventory = await _context.SoftwareInventories
                .FirstOrDefaultAsync(x => x.Id == swInventoryId);

            if (swInventory == null)
                return new Response<string>(null, false, "Licence inventory not found.");


            // Define directory structure
            string folderPath = Path.Combine(rootPath, "documents", "sw", DateTime.Now.Year.ToString(), DateTime.Now.ToString("MMM"));
            Directory.CreateDirectory(folderPath);

            // Extract file extension safely
            string fileExtension = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(fileExtension))
                return new Response<string>(null, false, "Invalid file type. File must have an extension.");

            // Generate a unique file name
            string fileName = $"sw_{swInventoryId}_{DateTime.Now.Ticks}{fileExtension}";

            // Save the file
            string filePath = Path.Combine(folderPath, fileName);
            await using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Construct file URL
            string fileUrl = $"{baseUrl}documents/sw/{DateTime.Now.Year}/{DateTime.Now:MMM}/{fileName}";

            // Save changes
            swInventory.DocPath = fileUrl;
            await _context.SaveChangesAsync();

            return new Response<string>(fileUrl, true, "File uploaded successfully.");

        }

        public async Task<Response<LicenseInventoriesTransactionDto>> AllocateLicenseAsync(LicenseInventoriesTransactionDto license, string userId)
        {
            var detailsTable = new DataTable();
            detailsTable.Columns.Add("TransactionId", typeof(int));
            detailsTable.Columns.Add("Type", typeof(string));
            foreach (var detail in license.SelectedAssetAccessories)
            {
                detailsTable.Rows.Add(detail.TransactionId, detail.Type);
            }
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@SoftwareId", license.SoftwareId);
            queryParameters.Add("@SoftwareName", license.SoftwareName);
            queryParameters.Add("@TargetUserId", license.UserId);
            queryParameters.Add("@AssignedDate", license.AssignedDate);
            queryParameters.Add("@Remarks", license.Remarks);
            queryParameters.Add("@TVPSoftwareLicenseItems", detailsTable.AsTableValuedParameter("TTSoftwareLicenseItems"));
            queryParameters.Add("@CreatedBy", userId);


            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_UserLicenceAllocate", param: queryParameters, commandType: CommandType.StoredProcedure);

                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");

            }



            //int status = 0; string message = string.Empty;
            //var queryParameters = new DynamicParameters();
            //queryParameters.Add("@SoftwareId", license.SoftwareId);
            //queryParameters.Add("@TargetUserId", license.UserId);
            //queryParameters.Add("@AssignedDate", license.AssignedDate);
            //queryParameters.Add("@Remarks", license.Remarks);       
            //queryParameters.Add("@CreatedBy", userId);
            //queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            //queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

            //using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            //{
            //    await connection.OpenAsync();
            //    var results = await connection.ExecuteAsync(sql: "SP_UserLicenceAllocate", param: queryParameters, commandType: CommandType.StoredProcedure);
            //    status = queryParameters.Get<int>("Status");
            //    message = queryParameters.Get<string>("Message");
            //}
            return new Response<LicenseInventoriesTransactionDto>(license, status == 1, message: message);
        }

        public async Task<Response<List<TransactionTypeDto>>> GetTransactionTypeAsync()
        {
            var transactionTypes = await (from b in _context.TransactionTypes
                                          where !b.IsDeleted
                                          select new TransactionTypeDto
                                          {
                                              Id = b.Id,
                                              Name = b.Name,
                                              IsActive = b.IsActive,
                                              DisplayOrder = b.DisplayOrder
                                          }).ToListAsync();

            var message = transactionTypes.Count != 0 ? $"Number of transaction(s) found: {transactionTypes.Count}" : "No transaction found.";
            return new Response<List<TransactionTypeDto>>(transactionTypes, transactionTypes.Count != 0, message: message);
        }

        public async Task<Response<List<LicenseTypeDto>>> GetLicenseTypeAsync()
        {
            var licenseTypes = await (from b in _context.LicenceTypes
                                      where !b.IsDeleted
                                      select new LicenseTypeDto
                                      {
                                          Id = b.Id,
                                          Name = b.Name,
                                          IsActive = b.IsActive,
                                          DisplayOrder = b.DisplayOrder
                                      }).ToListAsync();

            var message = licenseTypes.Count != 0 ? $"Number of licence(s) found: {licenseTypes.Count}" : "No licence found.";
            return new Response<List<LicenseTypeDto>>(licenseTypes, licenseTypes.Count != 0, message: message);
        }

        public async Task<PagedList<V_UserLicenseTransactions>> RetrievePaginatedUserLicenseTransactionAsync(SoftwareInventoriesParams inventoriesParams)
        {
            inventoriesParams.PageIndex = inventoriesParams.PageIndex > 0 ? inventoriesParams.PageIndex : 1;
            inventoriesParams.PageSize = inventoriesParams.PageSize > 0 ? inventoriesParams.PageSize : 10;

            var query = _context.V_UserLicenseTransactions;
              //.Where(r =>
              //    (string.IsNullOrWhiteSpace(inventoriesParams.AdminAssetCode) || r.AdminAssetCode.Contains(inventoriesParams.AdminAssetCode)) &&
              //    (string.IsNullOrWhiteSpace(inventoriesParams.SystemCode) || r.SystemCode.Contains(inventoriesParams.SystemCode)) &&
              //    (string.IsNullOrWhiteSpace(inventoriesParams.SAPCode) || r.SAPCode.Contains(inventoriesParams.SAPCode)) &&
              //    (string.IsNullOrWhiteSpace(inventoriesParams.DepartmentAssetCode) || r.DepartmentAssetCode.Contains(inventoriesParams.DepartmentAssetCode)) &&
              //    (string.IsNullOrWhiteSpace(inventoriesParams.LicenceNumber) || r.LicenceNumber.Contains(inventoriesParams.LicenceNumber))
              //);

            // Apply sorting

            query = inventoriesParams.Sort?.ToLower() switch
            {
                //"adminassetcode" => query.OrderBy(r => r.AdminAssetCode),
                //"systemcode" => query.OrderBy(r => r.SystemCode),
                //"sapcode" => query.OrderBy(r => r.SAPCode),
               // _ => query.OrderByDescending(r => r.Id) // Default sort
            };

            var userDtoQuery = query.Select(r => new V_UserLicenseTransactions
            {
                Id = r.Id,
                TransactionType = r.TransactionType,
                IsActive = r.IsActive,
                OrganizationName = r.OrganizationName,
                DepartmentName = r.DepartmentName,
                TransactionTimeStamp = r.TransactionTimeStamp,
                Remark = r.Remark,
                SystemCode = r.SystemCode,
                SAPCode = r.SAPCode,
                AdminAssetCode = r.AdminAssetCode,
                DepartmentAssetCode = r.DepartmentAssetCode,
                LicenceNumber = r.LicenceNumber,
                UserName = r.UserName,
                FirstName = r.FirstName,
                LastName = r.LastName,
                PurchaseDate = r.PurchaseDate,
                ExpireDate = r.ExpireDate,
                InvoiceDate = r.InvoiceDate,
                LicenceInventoryId = r.LicenceInventoryId,
                IsReturn = r.IsReturn,
                ReturnDone = r.ReturnDone,
                LicenceId = r.LicenceId,

            });

            return await PagedList<V_UserLicenseTransactions>.CreateAsync(userDtoQuery, inventoriesParams.PageIndex, inventoriesParams.PageSize);
        }

        public async Task<Response<LicenseInventoriesTransactionDto>> ReturnUserLicenseAsync(LicenseInventoriesTransactionDto license, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);

            int status = 0;
            string message = string.Empty;

            var queryParameters = new DynamicParameters();
            //queryParameters.Add("@Id", license.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            //queryParameters.Add("@LicenceInventoryId", license.LicenceInventoryId);
            //queryParameters.Add("@LicenceId", license.LicenceId);
            //queryParameters.Add("@TargetUserId", license.TargetUserId);
            //queryParameters.Add("@Remark", license.Remark);
            //queryParameters.Add("@ParentTransactionId", license.ParentTransactionId);
            //queryParameters.Add("@OrganizationId", user.OrganizationId);
            //queryParameters.Add("@DepartmentId", user.DepartmentId);
            //queryParameters.Add("@CreatedBy", user.Id);
            //queryParameters.Add("@UpdatedBy", license.UpdatedBy);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(
                    sql: "SP_UserLicenceReturn",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure
                );

                status = queryParameters.Get<int>("@Status");
                message = queryParameters.Get<string>("@Message");
                //license.Id = queryParameters.Get<int>("@Id");
            }
            return new Response<LicenseInventoriesTransactionDto>(license, status == 1, message: message);
        }

        public async Task<Response<object>> DeleteSoftwareLicenseAsync(int id)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", id, DbType.Int32);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();

                await connection.ExecuteAsync(
                    sql: "dbo.sp_SoftDeleteSoftwareInventory",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure
                );

                var status = queryParameters.Get<int>("@Status");
                var message = queryParameters.Get<string>("@Message");

                if (status == 1)
                {
                    return new Response<object>(
                        data: null,
                        succeeded: true,
                        message: string.IsNullOrWhiteSpace(message) ? "Software deleted successfully." : message
                    );
                }
                else
                {
                    return new Response<object>(
                        data: null,
                        succeeded: false,
                        message: string.IsNullOrWhiteSpace(message) ? "Delete failed." : message
                    );
                }
            }
            catch (Exception ex)
            {
                // Optional: log ex
                return new Response<object>(null, false, message: $"Delete failed: {ex.Message}");
            }
        }

        public async Task<Response<List<AvailableSoftwareDto>>> GetAvailableSoftwareForAllocationAsync(string userId)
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

                var results = await connection.QueryAsync<AvailableSoftwareDto>(
                    "SP_GetAvailableSoftwareForAllocation",
                    queryParameters,
                    commandType: CommandType.StoredProcedure
                );

                var accessoryList = results.AsList(); // More efficient than ToList()

                return new Response<List<AvailableSoftwareDto>>(
                    accessoryList,
                    accessoryList.Count > 0, // More explicit than Any()
                    "Data fetched successfully"
                );
            }
            catch (SqlException ex)
            {
                // Log the exception (assuming you have a logger)
                _logger.LogError(ex, "Database error occurred while fetching accessories for UserId: {UserId}", userId);
                return new Response<List<AvailableSoftwareDto>>(
                    new List<AvailableSoftwareDto>(),
                    false,
                    $"Database error: {ex.Message}"
                );
            }
            catch (Exception ex)
            {
                // Log unexpected errors
                _logger.LogError(ex, "Unexpected error occurred while fetching accessories for UserId: {UserId}", userId);
                return new Response<List<AvailableSoftwareDto>>(
                    new List<AvailableSoftwareDto>(),
                    false,
                    "An unexpected error occurred"
                );
            }
        }

    }
}
