using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.IRepository;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System.Data;
using OfficeOpenXml.Table;
using OfficeOpenXml.Style;
namespace AMS.Service.Repository
{

    public class ModelService(ApplicationDbContext context, IConfiguration config, IdentityContextDto identityContext) : IModelService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IConfiguration _config = config;
        private readonly IdentityContextDto _identityContext = identityContext;

        #region Model Masters
        public async Task<Response<ModelMasterDto>> CreateModelAsync(ModelMasterDto model)
        {
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", model.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Model", model.Model);
            queryParameters.Add("@AssetId", model.AssetId);
            queryParameters.Add("@BrandId", model.BrandId);
            queryParameters.Add("@CreatedBy", model.CreatedBy);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageModel", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                model.Id = queryParameters.Get<int>("Id");
            }
            return new Response<ModelMasterDto>(model, status == 1, message: message);
        }

        public async Task<Response<List<ModelDto>>> GetModelAsync()
        {

            // Fetch non-deleted models with their related assets and brands
            var models = await _context.ModelMasters
                .Where(model => !model.IsDeleted)
                .Join(
                    _context.AssetMasters,
                    model => model.AssetId, // Join on AssetId in ModelMasters
                    asset => asset.Id,      // Match AssetId in AssetMasters
                    (model, asset) => new { Model = model, Asset = asset } // Combine Model and Asset
                )
                .Join(
                    _context.BrandMasters,
                    combined => combined.Model.BrandId, // Join on BrandId in ModelMasters
                    brand => brand.Id,                  // Match BrandId in BrandMasters
                    (combined, brand) => new ModelDto
                    {
                        Id = combined.Model.Id,
                        Model = combined.Model.Model,
                        AssetId = combined.Model.AssetId,
                        AssetName = combined.Asset.Name,    // Access Asset Name from combined
                        BrandId = combined.Model.BrandId,
                        BrandName = brand.Name,             // Access Brand Name from BrandMasters
                        IsActive = combined.Model.IsActive,
                        DisplayOrder = combined.Model.DisplayOrder,
                        CreatedDate = combined.Model.CreatedDate

                    }
                )
                .ToListAsync();
            var count = models.Count;
            var message = count > 0
                ? $"Number of model(s) found: {count}"
                : "No assets found.";

            return new Response<List<ModelDto>>(models, count > 0, message);
        }

        public async Task<PagedList<ModelDto>> RetrievePaginatedModelsAsync(ModelParam modelParam)
        {
            // 1️⃣ Validate & normalize pagination parameters
            int pageIndex = Math.Max(modelParam.PageIndex, 1);
            int pageSize = Math.Max(modelParam.PageSize, 10);

            // 2️⃣ Build LINQ query with joins and filtering
            var query = _context.ModelMasters
                .Where(model => !model.IsDeleted)
                .Join(_context.AssetMasters.Where(r => !r.IsDeleted), model => model.AssetId, asset => asset.Id, (model, asset) => new { model, asset })
                .Join(_context.BrandMasters.Where(r => !r.IsDeleted), x => x.model.BrandId, brand => brand.Id, (x, brand) => new ModelDto
                {
                    Id = x.model.Id,
                    Model = x.model.Model,
                    AssetId = x.asset.Id,
                    AssetName = x.asset.Name,
                    BrandId = brand.Id,
                    BrandName = brand.Name,
                    IsActive = x.model.IsActive,
                    DisplayOrder = x.model.DisplayOrder,
                    CreatedDate = x.model.CreatedDate
                })
                .Where(dto =>
                    (string.IsNullOrWhiteSpace(modelParam.Model) || dto.Model.Contains(modelParam.Model)) &&
                    (string.IsNullOrWhiteSpace(modelParam.Asset) || dto.AssetName.Contains(modelParam.Asset)) &&
                    (string.IsNullOrWhiteSpace(modelParam.Brand) || dto.BrandName.Contains(modelParam.Brand)))
                .AsQueryable();

            // 3️⃣ Apply sorting dynamically
            if (!string.IsNullOrWhiteSpace(modelParam.Sort))
            {
                var sortParts = modelParam.Sort.Split(' '); // Split by space ("model asc" → ["model", "asc"])
                string sortColumn = sortParts[0].ToLower(); // Column name (model, createddate, etc.)
                bool isDescending = sortParts.Length > 1 && sortParts[1].ToLower() == "desc"; // Check order

                query = sortColumn switch
                {
                    "model" => isDescending ? query.OrderByDescending(r => r.Model) : query.OrderBy(r => r.Model),
                    "displayorder" => isDescending ? query.OrderByDescending(r => r.DisplayOrder) : query.OrderBy(r => r.DisplayOrder),
                    _ => query.OrderBy(r => r.DisplayOrder) // Default sorting
                };
            }

            // 4️⃣ Return paginated results
            return await PagedList<ModelDto>.CreateAsync(query, pageIndex, pageSize);
        }


        public async Task<Response<List<ModelDto>>> GetModelsByUserContextAsync()
        {
            var models = new List<ModelDto>(); // Use a descriptive name for the list
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", _identityContext.UserId);
            queryParameters.Add("@OrganizationId", _identityContext.OrganizationId);
            queryParameters.Add("@DepartmentId", _identityContext.DepartmentId);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.QueryMultipleAsync(sql: "SP_GetModel", param: queryParameters, commandType: CommandType.StoredProcedure);
                models = results.Read<ModelDto>().ToList(); // Assuming SP_GetModel returns a list of ModelDto
            }
            var message = models.Count > 0 ? $"Number of model(s) found: {models.Count}" : "No assets found.";
            return new Response<List<ModelDto>>(models, models.Any(), message: message); // Return the list of models
        }

        public async Task<Response<ModelDto>> UpdateModelStatusAsync(int id, int userId)
        {
            var assetDb = await _context.ModelMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (assetDb == null)
            {
                return new Response<ModelDto>(null, false, message: "No model found.");
            }
            assetDb.IsActive = !assetDb.IsActive;
            assetDb.UpdatedBy = userId;
            assetDb.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var modelDto = new ModelDto
            {
                Id = assetDb.Id,
                Model = assetDb.Model,
                IsActive = assetDb.IsActive,
                AssetId = assetDb.AssetId,
                BrandId = assetDb.AssetId,
            };
            return new Response<ModelDto>(modelDto, true, message: "model status updated successfully.");
        }

        public async Task<Response<ModelDto>> DeleteModelAsync(int id, int userId)
        {
            var assetDb = await _context.ModelMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (assetDb == null)
            {
                return new Response<ModelDto>(null, false, message: "No model found.");
            }
            assetDb.IsActive = false;
            assetDb.IsDeleted = true;
            assetDb.DeletedBy = userId;
            assetDb.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<ModelDto>(null, true, message: "model deleted successfully.");
        }

        public async Task<byte[]> ExcelExportAsync()
        {
            // Fetch model data with joins
            var models = await _context.ModelMasters
                .Where(model => !model.IsDeleted)
                .Join(
                    _context.AssetMasters.Where(a => !a.IsDeleted),
                    model => model.AssetId,
                    asset => asset.Id,
                    (model, asset) => new { Model = model, Asset = asset }
                )
                .Join(
                    _context.BrandMasters.Where(b => !b.IsDeleted),
                    combined => combined.Model.BrandId,
                    brand => brand.Id,
                    (combined, brand) => new ModelDto
                    {
                        Model = combined.Model.Model,
                        AssetName = combined.Asset.Name,
                        BrandName = brand.Name,
                        IsActive = combined.Model.IsActive,
                        CreatedDate = combined.Model.CreatedDate
                    }
                )
                .ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Models");

            // Define headers
            var headers = new[] { "Model", "Asset Name", "Brand Name", "Is Active", "Created Date" };

            // Add headers with formatting
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
                worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                worksheet.Cells[1, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Add data rows using LoadFromCollection for better performance
            worksheet.Cells["A2"].LoadFromCollection(models.Select(m => new
            {
                m.Model,
                m.AssetName,
                m.BrandName,
                IsActive = m.IsActive ? "Yes" : "No",
                m.CreatedDate // No need to convert to string; format applied separately
            }), false);

            // Get the last row index
            int totalRows = models.Count + 1;

            // Format the Created Date column properly
            worksheet.Cells[$"E2:E{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy";

            // Apply a table style
            var tableRange = $"A1:E{totalRows}";
            var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "ModelTable");
            table.TableStyle = TableStyles.Medium6; // Medium Blue Table Style
            table.ShowFilter = true; // Enable filtering

            // Auto-fit columns safely
            if (worksheet.Dimension != null)
            {
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            }

            // Return the Excel file as a byte array
            return package.GetAsByteArray();
        }


        public async Task<Response<List<ModelDto>>> GetModelsForBrandAndAssetAsync(int brandId, int assetId)
        {

            // Fetch non-deleted models with their related assets and brands
            var models = await _context.ModelMasters
                .Where(model => !model.IsDeleted && model.IsActive == true && model.BrandId == brandId && model.AssetId == assetId)
                .Join(
                    _context.AssetMasters,
                    model => model.AssetId, // Join on AssetId in ModelMasters
                    asset => asset.Id,      // Match AssetId in AssetMasters
                    (model, asset) => new { Model = model, Asset = asset } // Combine Model and Asset
                )
                .Join(
                    _context.BrandMasters,
                    combined => combined.Model.BrandId, // Join on BrandId in ModelMasters
                    brand => brand.Id,                  // Match BrandId in BrandMasters
                    (combined, brand) => new ModelDto
                    {
                        Id = combined.Model.Id,
                        Model = combined.Model.Model,
                        AssetId = combined.Model.AssetId,
                        AssetName = combined.Asset.Name,    // Access Asset Name from combined
                        BrandId = combined.Model.BrandId,
                        BrandName = brand.Name,             // Access Brand Name from BrandMasters
                        IsActive = combined.Model.IsActive,
                        DisplayOrder = combined.Model.DisplayOrder,
                        CreatedDate = combined.Model.CreatedDate

                    }
                )
                .ToListAsync();
            var count = models.Count;
            var message = count > 0
                ? $"Number of model(s) found: {count}"
                : "No assets found.";

            return new Response<List<ModelDto>>(models, count > 0, message);
        }


        public async Task<Response<List<ModelDto>>> GetAccessoryModelsByBrandAsync(int brandId)
        {
            // Fetch non-deleted accessory models for the specified brand
            var models = await _context.ModelMasters
                .Where(model => !model.IsDeleted && model.IsActive && model.BrandId == brandId && model.IsAccessoryModel == 1)
                .Join(
                    _context.BrandMasters,
                    model => model.BrandId, // Join on BrandId in ModelMasters
                    brand => brand.Id,      // Match BrandId in BrandMasters
                    (model, brand) => new ModelDto
                    {
                        Id = model.Id,
                        Model = model.Model,
                        BrandId = model.BrandId,
                        BrandName = brand.Name,  // Access Brand Name from BrandMasters
                        IsActive = model.IsActive,
                        DisplayOrder = model.DisplayOrder,
                        CreatedDate = model.CreatedDate
                    }
                )
                .ToListAsync();

            var count = models.Count;
            var message = count > 0
                ? $"Number of accessory model(s) found: {count}"
                : "No accessory models found.";

            return new Response<List<ModelDto>>(models, count > 0, message);
        }

        
        public async Task<Response<ModelMasterDto>> CreateAccessoryModelAsync(ModelMasterDto model)
        {
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", model.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Model", model.Model);
            queryParameters.Add("@BrandId", model.BrandId);
            queryParameters.Add("@CreatedBy", model.CreatedBy);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageAccessoryModel", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                model.Id = queryParameters.Get<int>("Id");
            }
            return new Response<ModelMasterDto>(model, status == 1, message: message);
        }

         

        #endregion
    }
}
