using AMS.DataAccess.Data;
using AMS.Model.Dto.InternalPurchaseRequests;
using AMS.Model.Dto;
using AMS.Model.Dto.Logistics;
using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Entities.Masters;
using AMS.Model.Response;
using AMS.Service.IRepository;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Linq.Dynamic.Core;

namespace AMS.Service.Repository
{
    public class MasterDataService(ApplicationDbContext context, IdentityContextDto identityContext, IConfiguration config) : IMasterDataService
    {

        private readonly ApplicationDbContext _context = context;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly IConfiguration _config = config;

        public async Task<Response<List<AgeMasterDto>>> GetAssetAgeAsync()
        {

            var types = await _context.AgeMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new AgeMasterDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                    CreatedDate = r.CreatedDate
                }).ToListAsync();

            var count = types.Count;
            var message = count > 0
                ? $"Number of age(s) found: {count}"
                : "No age found.";

            return new Response<List<AgeMasterDto>>(types, count > 0, message);
        }

        public async Task<Response<List<CriteriaJustificationMasterDto>>> GetJustificationCriteriaAsync()
        {

            var types = await _context.JustificationCriteriaMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new CriteriaJustificationMasterDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                    CreatedDate = r.CreatedDate
                }).ToListAsync();

            var count = types.Count;
            var message = count > 0
                ? $"Number of Criteria Justification(s) found: {count}"
                : "No Criteria Justification found.";

            return new Response<List<CriteriaJustificationMasterDto>>(types, count > 0, message);
        }

        public async Task<Response<List<StockCategoryDto>>> GetStockCategoryAsync()
        {

            var stocks = await _context.StockCategories
                .Where(r => !r.IsDeleted)
                .Select(r => new StockCategoryDto
                {
                    Id = r.Id,
                    Code = r.Code,
                    Name = r.Name,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                }).ToListAsync();

            var count = stocks.Count;
            var message = count > 0
                ? $"Number of Stock Category(s) found: {count}"
                : "No Stock Category found.";

            return new Response<List<StockCategoryDto>>(stocks, count > 0, message);
        }

        public async Task<Response<List<ConditionMasterDto>>> GetConditionAsync()
        {

            var conditions = await _context.ConditionMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new ConditionMasterDto
                {
                    Id = r.Id,
                    Code = r.Code,
                    Name = r.Name,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                }).ToListAsync();

            var count = conditions.Count;
            var message = count > 0
                ? $"Number of Stock Condition(s) found: {count}"
                : "No Stock found.";

            return new Response<List<ConditionMasterDto>>(conditions, count > 0, message);
        }

        public async Task<Response<List<AssetStatusDto>>> GetAssetStatusAsync()
        {

            var assetstatus = await _context.AssetStatus
                .Select(r => new AssetStatusDto
                {
                    Id = r.Id,
                    StatusName = r.StatusName,
                }).OrderBy(o => o.Id).ToListAsync();

            var count = assetstatus.Count;
            var message = count > 0
                ? $"Number of Asset Status(s) found: {count}"
                : "No Stock found.";

            return new Response<List<AssetStatusDto>>(assetstatus, count > 0, message);
        }

        public async Task<Response<List<StatusMasterDto>>> GetStatusAsync(int groupType)
        {

            var status = await _context.StatusMasters.Where(sm => sm.GroupType == groupType)
                .Where(r => !r.IsDeleted)
                .Select(r => new StatusMasterDto
                {
                    Id = r.Id,
                    Code = r.Code,
                    Name = r.Name,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                }).ToListAsync();

            var count = status.Count;
            var message = count > 0
                ? $"Number of Statues found: {count}"
                : "No Statues found.";

            return new Response<List<StatusMasterDto>>(status, count > 0, message);
        }

        public async Task<Response<object>> GetAssetConfigurationSpecificationsAsync(string type)
        {
            var configuration = await _context.ViewHardwareSpecifications.Where(sm => sm.TypeName == type)
                .Where(r => !r.IsDeleted)
                .Select(r => new
                {
                    r.Id,
                    r.Name,
                    r.IsActive,
                    r.DisplayOrder,
                }).ToListAsync();

            var count = configuration.Count;
            var message = count > 0
                ? $"Number of configurations found: {count}"
                : "No configurations found.";

            return new Response<object>(configuration, count > 0, message);
        }

        public async Task<Response<List<UserGroupDto>>> GetUserGroupsAsync()
        {
            var userGroups = await _context.UserGroupDirectories
                         .Where(b => !b.IsDeleted)
                         .Select(b => new UserGroupDto
                         {
                             Id = b.Id,
                             GroupName = b.GroupName,
                             Mailid = b.Mailid,
                             IsDeleted = b.IsDeleted
                         })
                         .Distinct()
                         .ToListAsync();
            var message = userGroups.Count != 0 ? $"Number of User Group(s) found: {userGroups.Count}" : "No licence found.";
            return new Response<List<UserGroupDto>>(userGroups, userGroups.Count != 0, message: message);
        }

        public async Task<Response<HardwareSpecificationDto>> CreateHardwareSpecificationAsync(HardwareSpecificationDto request)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@ItemType", request.ItemType);
            queryParameters.Add("@HardwareSpecifications", request.HardwareSpecifications);
            queryParameters.Add("@Capacity", request.Capacity);
            queryParameters.Add("@Unit", request.Unit);
            queryParameters.Add("@CreateBy", _identityContext.UserId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var result = await connection.ExecuteAsync(sql: "SP_CreateHardwareSpecifications", param: queryParameters,
                    commandType: CommandType.StoredProcedure);
            }

            request.Id = queryParameters.Get<int>("@Id");
            var status = queryParameters.Get<int>("@Status");
            var message = queryParameters.Get<string>("@Message");

            return new Response<HardwareSpecificationDto>(request, status == 1, message: message);
        }

        public async Task<Response<List<ProblemMasterDto>>> GetProblemsAsync()
        {
            var problems = await _context.ProblemMasters
                .Where(p => p.IsActive && !p.IsDeleted) // agar sirf active chahiye toh filter kar lo
                .OrderBy(p => p.Name)
                .Select(p => new ProblemMasterDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Code = p.Code,
                    IsActive = p.IsActive,
                    DisplayOrder = p.DisplayOrder,
                    CreatedDate = p.CreatedDate

                })
                .ToListAsync();

            var count = problems.Count;

            var message = count > 0
                ? $"Number of problems found: {count}"
                : "No problems found.";

            return new Response<List<ProblemMasterDto>>(problems, count > 0, message);
        }

        // 🔹 Add or Update Problem (Upsert)
        public async Task<Response<bool>> UpsertProblemAsync(ProblemMasterRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return Response<bool>.Fail("Problem name is required.");

            // 🔍 Duplicate check (Update ke time bhi)
            var duplicate = await _context.ProblemMasters
                .AnyAsync(x => x.Name == dto.Name && x.Id != dto.Id && !x.IsDeleted);

            if (duplicate)
                return Response<bool>.Fail("Problem name already exists.");

            ProblemMaster entity;

            if (dto.Id > 0)
            {
                // 🔹 Update
                entity = await _context.ProblemMasters.FirstOrDefaultAsync(x => x.Id == dto.Id);
                if (entity == null)
                    return Response<bool>.Fail("Problem not found.");

                entity.Name = dto.Name;
                entity.UpdatedBy = _identityContext.UserId;
                entity.UpdatedDate = DateTime.UtcNow;
            }
            else
            {
                // 🔹 DisplayOrder optimized query (COUNT only)
                var nextOrder = await _context.ProblemMasters.CountAsync() + 1;

                // 🔹 Add New
                entity = new ProblemMaster
                {
                    Name = dto.Name,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = _identityContext.UserId,
                    DisplayOrder = nextOrder,
                    IsActive = true,
                    IsDeleted = false
                };

                await _context.ProblemMasters.AddAsync(entity);
            }

            try
            {
                await _context.SaveChangesAsync();
                return Response<bool>.Success(true, dto.Id > 0 ? "Updated successfully." : "Saved successfully.");
            }
            catch (DbUpdateException ex)
            {
                var msg = ex.InnerException?.Message ?? "";

                if (msg.Contains("UQ_ProblemMaster_Name"))
                    return Response<bool>.Fail("Problem name already exists.");

                return Response<bool>.Fail($"Database error: {msg}");
            }
            catch (Exception ex)
            {
                return Response<bool>.Fail($"Unexpected error: {ex.Message}");
            }
        }


        // 🔹 Delete Problem
        public async Task<Response<bool>> DeleteProblemAsync(int id)
        {
            var entity = await _context.ProblemMasters.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                return Response<bool>.Fail("Problem not found.");

            entity.IsDeleted = true;
            entity.DeletedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Response<bool>.Success(true, "Deleted successfully");
        }


        public async Task<Response<List<SupplierTypeMasterDto>>> SupplierTypeAsync()
        {

            var types = await _context.SupplierTypeMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new SupplierTypeMasterDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    IsActive = r.IsActive,
                    CreatedDate = r.CreatedDate
                }).ToListAsync();

            var count = types.Count;
            var message = count > 0
                ? $"Number of supplier type(s) found: {count}"
                : "No supplier type found.";

            return new Response<List<SupplierTypeMasterDto>>(types, count > 0, message);
        }

    }
}
