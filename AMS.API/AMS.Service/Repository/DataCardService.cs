using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.DatacardDto;
using AMS.Model.Dto.Exports;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Views;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AutoMapper;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OfficeOpenXml.Table;
using Microsoft.Extensions.Logging;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Service.Helper.Excel;

namespace AMS.Service.Repository
{
    public class DataCardService(ApplicationDbContext context, IMapper mapper, IConfiguration config,
        UtilityService utilityService, BulkInsertUtility bulkInsertUtility, ILogger<DataCardService> logger) : IDataCardService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly BulkInsertUtility _bulkInsertUtility = bulkInsertUtility;
        private readonly ILogger<DataCardService> _logger = logger;

        #region DataCard
        public async Task<Response<DataCardDto>> CreateDataCardAsync(DataCardDto asset, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);

            int status = 0;
            string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", asset.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@serviceprovider", asset.ServiceProvider);
            queryParameters.Add("@datacardnumber", asset.DatacardNumber);
            queryParameters.Add("@simnumber", asset.SimNumber);
            queryParameters.Add("@accountNo", asset.AccountNo);
            queryParameters.Add("@rental", asset.Rental);
            queryParameters.Add("@connectiontype", asset.ConnectionType);
            queryParameters.Add("@dateofissue", asset.DateofIssue);
            queryParameters.Add("@suspendeddate", asset.SuspendedDate);
            queryParameters.Add("@isactive", asset.IsActive);
            queryParameters.Add("@DepartmentId", user.DepartmentId);
            queryParameters.Add("@OrganizationId", user.OrganizationId);
            //queryParameters.Add("@Remark", asset.Remarks);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@ConditionId", asset.ConditionId);

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(
                    sql: "SP_ManageDatacard",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure
                );

                status = queryParameters.Get<int>("@Status");
                message = queryParameters.Get<string>("@Message");
                asset.Id = queryParameters.Get<int>("@Id");
            }

            return new Response<DataCardDto>(asset, status == 1, message: message);
        }


        public async Task<Response<List<AssetDto>>> GetdatacardByUserContextAsync(IdentityContextDto identity)
        {
            var models = new List<AssetDto>(); // Use a descriptive name for the list
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", identity.UserId);
            queryParameters.Add("@OrganizationId", identity.OrganizationId);
            queryParameters.Add("@DepartmentId", identity.DepartmentId);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.QueryMultipleAsync(sql: "SP_GetAssete", param: queryParameters, commandType: CommandType.StoredProcedure);
                models = results.Read<AssetDto>().ToList(); // Assuming SP_GetModel returns a list of ModelDto
            }
            var message = models.Count > 0 ? $"Number of model(s) found: {models.Count}" : "No assets found.";
            return new Response<List<AssetDto>>(models, models.Any(), message: message); // Return the list of models
        }
        #endregion


        public async Task<PagedList<ViewDatacardInventoryDto>> RetrievePaginateddatacardInverntoriesAsync(DatacardInventoryParams inventoryParams, string userId)
        {
            try
            {
                var user = await _utilityService.GetUserByIdAsync(userId);

                // Ensure valid pagination parameters
                inventoryParams.PageIndex = Math.Max(inventoryParams.PageIndex, 1);
                inventoryParams.PageSize = Math.Max(inventoryParams.PageSize, 10);

                int pageIndex = Math.Max(inventoryParams.PageIndex, 1);
                int pageSize = Math.Max(inventoryParams.PageSize, 10);

                //Construct the base query with filters applied
                var query = BuildDatacardInventoryQuery(inventoryParams, user);
                // Apply sorting dynamically
                if (!string.IsNullOrWhiteSpace(inventoryParams.Sort))
                {
                    bool isDescending = inventoryParams.Sort.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
                    string sortColumn = inventoryParams.Sort.Split(' ')[0].ToLower();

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
                var viewAssetInventories = _mapper.ProjectTo<ViewDatacardInventoryDto>(query);
                // Return paginated result
                return await PagedList<ViewDatacardInventoryDto>.CreateAsync(viewAssetInventories, inventoryParams.PageIndex, inventoryParams.PageSize);
            }
            catch (Exception ex)
            {


                // Throw a more meaningful exception for higher-level handling
                throw new ApplicationException("Something went wrong while retrieving datacard inventories.", ex);
            }
        }

        private IQueryable<ViewDatacardInventory> BuildDatacardInventoryQuery(DatacardInventoryParams inventoryParams, UserDetailDto user)
        {
            var query = _context.V_DatacardInventories
                .Where(r => !r.IsDeleted)
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.ServiceProvider) || (r.ServiceProvider != null && r.ServiceProvider.Contains(inventoryParams.ServiceProvider)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.DatacardNumber) || r.DatacardNumber.ToString().Contains(inventoryParams.DatacardNumber))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Status) || (r.Status != null && r.Status.Contains(inventoryParams.Status)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.SimNumber) || (r.SimNumber != null && r.SimNumber.Contains(inventoryParams.SimNumber)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.AccountNo) || (r.AccountNo != null && r.AccountNo.Contains(inventoryParams.AccountNo)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Rental) || r.Rental.ToString().Contains(inventoryParams.Rental))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.ConnectionType) || (r.ConnectionType != null && r.ConnectionType.Contains(inventoryParams.ConnectionType)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.WorkdayId) || (r.WorkdayId != null && r.WorkdayId.Contains(inventoryParams.WorkdayId)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.EmployeeCode) || (r.EmployeeCode != null && r.EmployeeCode.Contains(inventoryParams.EmployeeCode)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.LastAssignedUser) || (r.LastAssignedUser != null && r.LastAssignedUser.Contains(inventoryParams.LastAssignedUser)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Email) || (r.Email != null && r.Email.Contains(inventoryParams.Email)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.HRPosition) || (r.HRPosition != null && r.HRPosition.Contains(inventoryParams.HRPosition)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.ContactNumber) || (r.ContactNumber != null && r.ContactNumber.Contains(inventoryParams.ContactNumber)))
                .Where(r => !inventoryParams.AllocatedDate.HasValue || r.AllocatedDate == inventoryParams.AllocatedDate)
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.PreviouslyUser) || (r.PreviouslyUser != null && r.PreviouslyUser.Contains(inventoryParams.PreviouslyUser)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.ReturnedToUser) || (r.ReturnedToUser != null && r.ReturnedToUser.Contains(inventoryParams.ReturnedToUser)))
                .Where(r => !inventoryParams.ReturnedDate.HasValue || r.ReturnedDate == inventoryParams.ReturnedDate)
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Department) || (r.Department != null && r.Department.Contains(inventoryParams.Department)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Organization) || (r.Organization != null && r.Organization.Contains(inventoryParams.Organization)))
                .Where(r => !inventoryParams.DateofIssue.HasValue || r.DateofIssue == inventoryParams.DateofIssue)
                .Where(r => !inventoryParams.SuspendedDate.HasValue || r.SuspendedDate == inventoryParams.SuspendedDate)
                .Where(r => !inventoryParams.CreatedDate.HasValue || r.CreatedDate == inventoryParams.CreatedDate)
                .Where(r => !inventoryParams.UpdatedDate.HasValue || r.UpdatedDate == inventoryParams.UpdatedDate)
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.AssetCondition) || (r.AssetCondition != null && r.AssetCondition.Contains(inventoryParams.AssetCondition)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.IsActiveStatus) || (r.IsActiveStatus != null && r.IsActiveStatus.Contains(inventoryParams.IsActiveStatus)))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Branch) || (r.Branch != null && r.Branch.Contains(inventoryParams.Branch))) // ✅ fixed field
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Location) || (r.Location != null && r.Location.Contains(inventoryParams.Location))); // ✅ fixed field

            if (!user.Roles.Contains("SystemAdmin"))
            {
                query = query.Where(r => r.OrganizationId == user.OrganizationId);
            }

            if (!user.Roles.Contains("Admin") && !user.Roles.Contains("SystemAdmin"))
            {
                query = query.Where(r => r.DepartmentId == user.DepartmentId);
            }

            return query;
        }


        public async Task<PagedList<ViewDatacardInventoryDto>> RetrievePaginatedAllocatedDatacardAsync(DatacardInventoryParams inventoryParams, int assetId, bool IsAssigned, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);

            // Ensure valid pagination parameters
            inventoryParams.PageIndex = Math.Max(inventoryParams.PageIndex, 1);
            inventoryParams.PageSize = Math.Max(inventoryParams.PageSize, 10);

            int pageIndex = Math.Max(inventoryParams.PageIndex, 1);
            int pageSize = Math.Max(inventoryParams.PageSize, 10);

            //Construct the base query with filters applied
            var query = BuildDatacardInventoryQuery(inventoryParams, user);
            query = query.Where(q => q.IsAssigned == IsAssigned);
            // Apply sorting dynamically
            if (!string.IsNullOrWhiteSpace(inventoryParams.Sort))
            {
                bool isDescending = inventoryParams.Sort.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
                string sortColumn = inventoryParams.Sort.Split(' ')[0].ToLower();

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
            var viewAssetInventories = _mapper.ProjectTo<ViewDatacardInventoryDto>(query);
            // Return paginated result
            return await PagedList<ViewDatacardInventoryDto>.CreateAsync(viewAssetInventories, inventoryParams.PageIndex, inventoryParams.PageSize);
        }


        public async Task<Response<ViewDatacardInventoryDto>> GetdatacardByIdAsync(int id)
        {
            // Fetch asset by ID
            var datacardDb = await _context.V_DatacardInventories.FirstOrDefaultAsync(a => a.Id == id);

            // Map to DTO (handles null case properly)
            var datacard = _mapper.Map<ViewDatacardInventoryDto>(datacardDb);

            // Prepare response message
            var message = datacard != null ? "Data card found." : "No Data card found.";

            return new Response<ViewDatacardInventoryDto>(datacard, datacard != null, message);
        }

        public async Task<byte[]> ExcelExportAsync(DatacardInventoryParams inventoryParams, string userId)
        {
            try
            {
                var user = await _utilityService.GetUserByIdAsync(userId);
                var query = BuildDatacardInventoryQuery(inventoryParams, user);
                query = query.OrderByDescending(r => r.Id); // Default sorting

                var assets = await query.ToListAsync();
                var viewAssetInventories = _mapper.Map<List<ExcelDatacardInventoryDto>>(assets);

                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("Data Card Inventory");

                // ✅ Define headers explicitly to maintain order
                string[] headers = {
        "Status","Condition","Account No","Service Provider", "Data Card No", "SIM No",  "Connection Type","Monthly Rental",
        "DOP",  "Current User", "Email", "HR Position",
        "Contact Number", "Date of Issue", "Previously User", "Returned To", "Returned Date",
        "Department", "Organization", "Created Date"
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
                    worksheet.Cells[row, 1].Value = item.IsActiveStatus;
                    //worksheet.Cells[row, 2].Value = item.Status;
                    worksheet.Cells[row, 2].Value = item.AssetCondition;
                    worksheet.Cells[row, 3].Value = item.AccountNo;
                    worksheet.Cells[row, 4].Value = item.ServiceProvider;
                    worksheet.Cells[row, 5].Value = item.DatacardNumber;
                    worksheet.Cells[row, 6].Value = item.SimNumber;
                    worksheet.Cells[row, 7].Value = item.ConnectionType;
                    worksheet.Cells[row, 8].Value = item.Rental;
                    worksheet.Cells[row, 9].Value = item.DateofIssue.ToString("dd-MM-yyyy");
                    worksheet.Cells[row, 10].Value = item.LastAssignedUser;
                    worksheet.Cells[row, 11].Value = item.Email;
                    worksheet.Cells[row, 12].Value = item.HRPosition;
                    worksheet.Cells[row, 13].Value = item.ContactNumber;
                    worksheet.Cells[row, 14].Value = item.AllocatedDate?.ToString("dd-MM-yyyy HH:mm") ?? "";
                    worksheet.Cells[row, 15].Value = item.PreviouslyUser;
                    worksheet.Cells[row, 16].Value = item.ReturnedToUser;
                    worksheet.Cells[row, 17].Value = item.ReturnedDate?.ToString("dd-MM-yyyy") ?? "";
                    worksheet.Cells[row, 18].Value = item.Department;
                    worksheet.Cells[row, 19].Value = item.Organization;
                    //worksheet.Cells[row, 20].Value = item.AssetCondition;
                    worksheet.Cells[row, 20].Value = item.CreatedDate.ToString("dd-MM-yyyy");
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
                    var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "DatacardInventoryTable");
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

        public async Task<byte[]> ExportDataInventoryTemplate()
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("AddDatacard");

            // Define column headers
            string[] headers = [
                "Account No","Service Provider", "Data card Number", "SIM Number", "Monthly Rental",
                "Connection Type", "Date of Purchase"
            ];

            // Set headers
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
            }

            // Apply header styles (bold text, white font, blue background, center alignment)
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

            // Add two dummy rows
            string[][] dummyData =
                         {
                            [
                                "458548565858", "Airtel", "9858658565", "45258565956854859658", "299", "PDA", "2023-01-15"                              
                            ],
                            [
                                "152352653253", "Jio", "8758658565","85659352653254856521", "499","PDA","2023-05-12"
                            ]
                        };

            // Add dummy data rows
            for (int row = 0; row < dummyData.Length; row++)
            {
                for (int col = 0; col < dummyData[row].Length; col++)
                {
                    worksheet.Cells[row + 2, col + 1].Value = dummyData[row][col];
                }
            }


            //await  DataValidation(package.Workbook, worksheet);
            await DataValidationDatacardMulti(worksheet, package.Workbook);


            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Convert to byte array and return
            var stream = new MemoryStream();
            package.SaveAs(stream);
            stream.Position = 0;

            return package.GetAsByteArray();
        }

        private async Task DataValidationDatacardMulti(ExcelWorksheet worksheet, ExcelWorkbook workbook)
        {
            try { 
            // Create or get the hidden worksheet for validation lists
            var listSheet = workbook.Worksheets.FirstOrDefault(ws => ws.Name == "Lists")
                            ?? workbook.Worksheets.Add("Lists");
            listSheet.Hidden = eWorkSheetHidden.VeryHidden;
            listSheet.Cells.Clear();

            int currentListColumn = 1;

            // ---- Asset Names (Column E) ----
            var ServiceNames = await _context.ServiceProviders
                .Where(a => !string.IsNullOrWhiteSpace(a.Name))
                .Select(a => a.Name.Trim())
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();

            ExcelHelper.AddDropdownList(listSheet, worksheet, "Service Provider", ServiceNames, "B2:B1000", currentListColumn++);

            // ---- Branches (Column F) ----
            var connectiontype = await _context.ConnectionTypes // Fix: changed from BrandMasters to BranchMasters
                .Where(a => !string.IsNullOrWhiteSpace(a.Name))
                .Select(a => a.Name.Trim())
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();

            ExcelHelper.AddDropdownList(listSheet, worksheet, "Connection Type", connectiontype, "F2:F1000", currentListColumn++);
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<Response<List<ServiceProviderDto>>> GetActivteServiceProviderAsync()
        {
            _logger.LogInformation("Starting execution of GetActivteServicerproviderAsync method.");

            try
            {
                _logger.LogInformation("Querying the database for non-deleted Servicerproviders.");

                var serviceprovider = await (from b in _context.ServiceProviders
                                      where  b.IsActive == true
                                      select new ServiceProviderDto
                                      {
                                          Id = b.Id,
                                          Name = b.Name,
                                          IsActive = b.IsActive
                                      }).ToListAsync();

                _logger.LogInformation("Database query executed successfully.");

                var message = serviceprovider.Count != 0
                    ? $"Number of Servicerprovider(s) found: {serviceprovider.Count}"
                    : "No Servicerprovider found.";

                _logger.LogInformation(message);
                return new Response<List<ServiceProviderDto>>(serviceprovider, serviceprovider.Count != 0, message: message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while executing GetActivteServiceproviderAsync.");
                throw; // Re-throw the exception to be handled by the calling code or global exception handler
            }
            finally
            {
                _logger.LogInformation("Execution of GetServciceproviderAsync method completed.");
            }
        }

        public async Task<Response<List<ConnectionTypeDto>>> GetActivteConnectionTypeAsync()
        {
            _logger.LogInformation("Starting execution of GetActivteConnectiontypeAsync method.");

            try
            {
                _logger.LogInformation("Querying the database for non-deleted branches.");

                var connectiontype = await (from b in _context.ConnectionTypes
                                             where  b.IsActive == true
                                             select new ConnectionTypeDto
                                             {
                                                 Id = b.Id,
                                                 Name = b.Name,
                                                 IsActive = b.IsActive
                                             }).ToListAsync();

                _logger.LogInformation("Database query executed successfully.");

                var message = connectiontype.Count != 0
                    ? $"Number of connectiontype(s) found: {connectiontype.Count}"
                    : "No connectiontype found.";

                _logger.LogInformation(message);
                return new Response<List<ConnectionTypeDto>>(connectiontype, connectiontype.Count != 0, message: message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while executing GetActivteconnectiontypeAsync.");
                throw; // Re-throw the exception to be handled by the calling code or global exception handler
            }
            finally
            {
                _logger.LogInformation("Execution of GetBranchAsync method completed.");
            }
        }

        public async Task<Response<string>> ImportDatacardInventoryAsync(string requestNumber, bool updateSapAdminCode, string userId)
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
            // queryParameters.Add("@updateSapAdminCode", updateSapAdminCode, DbType.Boolean);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
           


            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);
            await connection.ExecuteAsync("SP_ImportDatacardInventories", queryParameters, commandType: CommandType.StoredProcedure)
                            .ConfigureAwait(false);


            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");
            return new Response<string>(null, status == 1, message);

        }

        public async Task<Response<object>> ValidateDatacardExcelAndDumpAsync(Stream fileStream, string userId)
        {
            if (fileStream == null || fileStream.Length == 0)
                return new Response<object>(null, false, "Invalid file stream.");

            var user = await _utilityService.GetUserByIdAsync(userId).ConfigureAwait(false);
            if (user == null)
                return new Response<object>(null, false, "User not found.");

            var assetData = ExcelHelper.ConvertExcelToDataTable(fileStream);
            if (assetData == null || assetData.Rows.Count == 0)
                return new Response<object>(null, false, "No data found in the uploaded file.");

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
                .Bulk_datacardInsertAsync(assetData, "DatacardInventoryImports", batchSize: 10000)
                .ConfigureAwait(false);

            if (rowsInserted == 0)
                return new Response<object>(null, false, "Bulk insert failed. No records were inserted.");

            var invalidEntries = await CheckInvalidAssetEntriesAsync(requestId.ToString()).ConfigureAwait(false);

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

        public async Task<List<InvalidAssetEntryDto>> CheckInvalidAssetEntriesAsync(string requestNumber)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RequestNumber", requestNumber, DbType.String);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var result = await connection.QueryAsync<InvalidAssetEntryDto>(
                "SP_CheckInvalidDatacardEntries",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            return result.ToList();
        }
   

    
    }
}