using AMS.DataAccess.Data;
using AMS.DataAccess.Functions;
using AMS.Model.Dto;
using AMS.Model.Dto.GatePassDto;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.Request.PurchaseOrder;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.GatePassView;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.Helper.Excel;
using AMS.Service.IRepository;
using AMS.Service.Notifications;
using AutoMapper;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Data;
using System.Reflection;


namespace AMS.Service.Repository
{
    public class GatePassService(ApplicationDbContext context, IdentityContextDto identityContext, IMapper mapper, IConfiguration config, UtilityService utilityService,
        BulkInsertUtility bulkInsertUtility,GatePassExportHelper gatePassExportHelper,GatePassEmailNotifier emailNotifier) : IGatePassService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly BulkInsertUtility _bulkInsertUtility = bulkInsertUtility;
        private readonly IdentityContextDto _identityContext = identityContext;
        GatePassExportHelper _gatePassExportHelper= gatePassExportHelper;
        private readonly GatePassEmailNotifier _emailNotifier = emailNotifier;


        public async Task<Response<GatePassInventoryDto>> CreateGatePassAsync(GatePassInventoryDto dto, string userId)
        {
            try
            {
                var user = await _utilityService.GetUserByIdAsync(userId);

                // ---------------------------------------------
                // 1️⃣ CREATE TVP DATATABLE FOR ASSETS
                // ---------------------------------------------
                var assetTable = new DataTable();
                assetTable.Columns.Add("AssetInventoryId", typeof(int));
                assetTable.Columns.Add("AdminAssetCode", typeof(string));
                assetTable.Columns.Add("SerialNumber", typeof(string));
                assetTable.Columns.Add("Asset", typeof(string));
                assetTable.Columns.Add("AssetType", typeof(string));
                assetTable.Columns.Add("Model", typeof(string));
                assetTable.Columns.Add("OriginalValue", typeof(string));

                foreach (var asset in dto.SelectedAssets)
                {
                    assetTable.Rows.Add(
                        asset.AssetInventoryId,
                        asset.AdminAssetCode,
                        asset.SerialNumber,
                        asset.Asset,
                        asset.AssetType,
                        asset.Model,
                        asset.OriginalValue


                    );
                }

                // ---------------------------------------------
                // 2️⃣ PREPARE PARAMETERS
                // ---------------------------------------------
                var queryParameters = new DynamicParameters();

                queryParameters.Add("@GatePassId", dto.Id);        // Input
                queryParameters.Add("@Model", dto.Model);
                queryParameters.Add("@PurchaseDate", dto.PurchaseDate);
                queryParameters.Add("@VendorName", dto.VendorName);
                queryParameters.Add("@VendorAddress", dto.VendorAddress);
                queryParameters.Add("@Remark", dto.Remark);
                queryParameters.Add("@Through", dto.Through);
                queryParameters.Add("@Purpose", dto.Purpose);
                queryParameters.Add("@PickupBy", dto.PickupBy);
                queryParameters.Add("@FromlocationId", dto.FromlocationId);
                queryParameters.Add("@TolocationId", dto.TolocationId);
                queryParameters.Add("@PickupContactNo", dto.PickupContactNo);
                queryParameters.Add("@ReturnableDate", dto.ReturnableDate);
                queryParameters.Add("@UserId", dto.UserId);
                queryParameters.Add("@EmployeeCode", dto.EmployeeCode);
                queryParameters.Add("@WorkdayId", dto.WorkdayId);
                queryParameters.Add("@EmployeeName", dto.EmployeeName);

                queryParameters.Add("@CreatedBy", user.Id);

                queryParameters.Add("@Assets", assetTable.AsTableValuedParameter("TVP_GatePassAssets"));

                // OUTPUT parameters (optional but useful)
                queryParameters.Add("@ResultMessage", dbType: DbType.String, size: 50, direction: ParameterDirection.Output);
                queryParameters.Add("@ReturnGatePassId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                // ---------------------------------------------
                // 3️⃣ EXECUTE STORED PROCEDURE (NO RESULT MAPPING)
                // ---------------------------------------------
                using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
                {
                    await connection.OpenAsync();

                    await connection.ExecuteAsync(
                        sql: "SP_SaveGatePass",
                        param: queryParameters,
                        commandType: CommandType.StoredProcedure
                    );
                }

                // ---------------------------------------------
                // 4️⃣ READ OUTPUT PARAMETERS
                // ---------------------------------------------
                var msg = queryParameters.Get<string>("@ResultMessage");
                var gatePassId = queryParameters.Get<int>("@ReturnGatePassId");

                // update dto Id (important for UI)
                dto.Id = gatePassId;
                if (gatePassId != 0)
                {
                    await _emailNotifier.NotifyOnSubmissionAsync(gatePassId);
                }
                else
                {
                    
                }

                // ---------------------------------------------
                // 5️⃣ FINAL RESPONSE
                // ---------------------------------------------
                return new Response<GatePassInventoryDto>(dto, true, msg);
            }
            catch (Exception ex)
            {
                return new Response<GatePassInventoryDto>(null, false, "Error: " + ex.Message);
            }
        }

        public async Task<PagedList<GatePassDetailsDto>> GetGatePassListByUserAsync(GatePassListParam gatepassParams,string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);

            gatepassParams.PageIndex = Math.Max(gatepassParams.PageIndex, 1);
            gatepassParams.PageSize = Math.Max(gatepassParams.PageSize, 10);

            var query = _gatePassExportHelper.BuildFilteredGatePassQuery(gatepassParams, user);

            // ------------------- SORTING -------------------
            if (!string.IsNullOrWhiteSpace(gatepassParams.Sort))
            {
                bool isDescending = gatepassParams.Sort.EndsWith(" desc");
                string sortColumn = gatepassParams.Sort.Split(' ')[0];

                var prop = typeof(GatePassDetailsDto).GetProperty(sortColumn,
                    BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

                if (prop != null)
                {
                    query = isDescending
                        ? query.OrderByDescending(x => EF.Property<object>(x, prop.Name))
                        : query.OrderBy(x => EF.Property<object>(x, prop.Name));
                }
                else
                {
                    query = query.OrderByDescending(x => x.GatePassId);
                }
            }
            else
            {
                query = query.OrderByDescending(x => x.GatePassId);
            }

            // ------------- TOTAL COUNT -------------
            int totalCount = await query.CountAsync();

            // ------------- PAGINATION RESULT -------------
            // ---------------- PAGED RESULT ----------------
            var pagedList = await PagedList<GatePassDetailsDto>.CreateAsync(
                query,
                gatepassParams.PageIndex,
                gatepassParams.PageSize
            );

            foreach (var item in pagedList)
            {
                item.MyApprovalStatus = item.Approvals
                    ?.FirstOrDefault(a => a.ApproverUserId == user.Id)
                    ?.Status;
            }

            return pagedList;
        }



        

        public async Task<Response<List<ViewAssetInventoryDto>>> FetchAssetApprovalListAsync(GatePassFilterDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@AssetId", filter.AssetId);
            queryParameters.Add("@DepartmentId", filter.DepartmentId);
            queryParameters.Add("@Gatepassupdate", filter.Gatepassupdate);
            queryParameters.Add("@SearchText", filter.SearchTxt);
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var result = await connection.QueryAsync<ViewAssetInventoryDto>(
                "SP_AssetDetailFilter_GatePass",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            return new Response<List<ViewAssetInventoryDto>>([.. result], result.Any(), result.Any() ? "Data fetched successfully." : "No records found.");
        }

        public async Task<Response<string>> ApproveGatePassAsync(ApproveGatePassRequest request,string userId)
        {
            var role = await DatabaseFunctions.GetUserPrimaryRoleAsync(_identityContext.UserId);
            var user = await _utilityService.GetUserByIdAsync(userId);

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@GatePassId", request.GatePassId);
                parameters.Add("@ApproverId", user.Id);
                parameters.Add("@DepartmentName", user.DepartmentName);
                parameters.Add("@RoleName", role);
                parameters.Add("@Action", request.Action);
                parameters.Add("@Remark", request.Remark);
                parameters.Add("@ResultMessage", dbType: DbType.String, size: 100, direction: ParameterDirection.Output);

                await connection.ExecuteAsync(
                    "SP_ApproveGatePass",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                string result = parameters.Get<string>("@ResultMessage");

                return new Response<string>(result, message: result);
            }
        }

        public async Task<GatePassPdfDto> GetGatePassPdfFromSP(string gatePassNumber)
        {
            using var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SP_GetGatePassPdfData";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@GatePassNumber", gatePassNumber));

            var reader = await cmd.ExecuteReaderAsync();

            GatePassPdfDto dto = new GatePassPdfDto();

            // ------------------------------------------
            // 1️⃣ HEADER
            // ------------------------------------------
            if (await reader.ReadAsync())
            {
                dto.GatePassId = reader.GetInt32(reader.GetOrdinal("GatePassId"));
                dto.GatePassNumber = reader["GatePassNumber"].ToString();
                dto.Model = reader["Model"].ToString();
                dto.VendorName = reader["VendorName"].ToString();
                dto.VendorAddress = reader["VendorAddress"].ToString();
                dto.Through = reader["Through"].ToString();
                dto.Purpose = reader["Purpose"].ToString();
                dto.Remark = reader["Remark"].ToString();
                dto.PickupBy = reader["PickupBy"].ToString();
                dto.PickupContactNo = reader["PickupContactNo"].ToString();
                dto.CreatedDate = Convert.ToDateTime(reader["CreatedDate"]);
                dto.FromlocationName = reader["FromlocationName"].ToString();
                dto.TolocationName = reader["TolocationName"].ToString();
                dto.ReturnableDate = reader["ReturnableDate"] as DateTime?;
                dto.CreatedByName = reader["CreatedByName"].ToString();
                dto.DepartmentName = reader["DepartmentName"].ToString();
                dto.WorkdayId = reader["WorkdayId"].ToString();
                dto.EmployeeCode = reader["EmployeeCode"].ToString();
                dto.Email = reader["Email"].ToString();
                dto.BranchName = reader["BranchName"].ToString();
                dto.PersonalPhoneNumber = reader["PersonalPhoneNumber"].ToString();
                dto.DesignationName = reader["DesignationName"].ToString();
            }

            // ------------------------------------------
            // 2️⃣ ASSETS
            // ------------------------------------------
            await reader.NextResultAsync();

            dto.Assets = new List<GatePassAssetDto>();

            while (await reader.ReadAsync())
            {
                dto.Assets.Add(new GatePassAssetDto
                {
                    AdminAssetCode = reader["AdminAssetCode"].ToString(),
                    SerialNumber = reader["SerialNumber"].ToString(),
                    Asset = reader["Asset"].ToString(),
                    Model = reader["Model"].ToString(),
                    OriginalValue = Convert.ToDecimal(reader["OriginalValue"]),
                    AssetType = reader["AssetType"].ToString(),
                });
            }

            // ------------------------------------------
            // 3️⃣ APPROVALS
            // ------------------------------------------
            await reader.NextResultAsync();

            dto.Approvals = new List<GatePassApprovalDto>();

            while (await reader.ReadAsync())
            {
                dto.Approvals.Add(new GatePassApprovalDto
                {
                    LevelOrder = (int)reader["LevelOrder"],
                    ApproverName = reader["ApproverName"].ToString(),
                    Remark = reader["Remark"].ToString(),
                    Status = reader["Status"].ToString(),
                    ActionDate = reader["ActionDate"] as DateTime?
                });
            }

            return dto;
        }


    }
}
