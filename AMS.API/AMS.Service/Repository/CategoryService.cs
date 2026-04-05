using AMS.DataAccess.Data;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Response;
using AMS.Service.IRepository;
using Dapper;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository
{
    public class CategoryService(ApplicationDbContext context, IConfiguration config, ILogger<CategoryService> logger) : ICategoryService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IConfiguration _config = config;
        private readonly ILogger<CategoryService> _logger = logger;

        #region Category

        public async Task<Response<CategoryMasterDto>> CreateCategoryAsync(CategoryMasterDto category, string userId)
        {
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", category.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", category.Name);
            queryParameters.Add("@Code", category.Code);
            queryParameters.Add("@DepreciationRate", category.DepreciationRate);
            queryParameters.Add("@LifespanInYears", category.LifespanInYears);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageCategory", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                category.Id = queryParameters.Get<int>("Id");
            }
            return new Response<CategoryMasterDto>(category, status == 1, message: message);
        }

        public async Task<Response<List<CategoryDto>>> GetCategoryAsync()
        {
            _logger.LogInformation("Starting execution of GetCategoryAsync method.");

            try
            {
                _logger.LogInformation("Querying the database for non-deleted categories.");

                var categories = await (from b in _context.CategoryMasters
                                        where !b.IsDeleted
                                        select new CategoryDto
                                        {
                                            Id = b.Id,
                                            Name = b.Name,
                                            Code = b.Code,
                                            DepreciationRate = b.DepreciationRate,
                                            LifespanInYears = (float)b.LifespanInYears,
                                            IsActive = b.IsActive,
                                            DisplayOrder = b.DisplayOrder,
                                            CreatedDate=b.CreatedDate
                                        }).ToListAsync();

                _logger.LogInformation("Database query executed successfully.");

                var message = categories.Count != 0
                    ? $"Number of category(s) found: {categories.Count}"
                    : "No category found.";

                _logger.LogInformation(message);

                return new Response<List<CategoryDto>>(categories, categories.Count != 0, message: message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while executing GetCategoryAsync.");
                throw; // Re-throw the exception to be handled by the calling code or global exception handler
            }
            finally
            {
                _logger.LogInformation("Execution of GetCategoryAsync method completed.");
            }
        }


        public async Task<Response<CategoryDto>> UpdateCategoryStatusAsync(int id, int userId)
        {
            var category = await _context.CategoryMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (category == null)
            {
                return new Response<CategoryDto>(null, false, message: "No category found.");
            }
            category.IsActive = !category.IsActive;
            category.UpdatedBy = userId;
            category.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var SubCategoryDto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                DepreciationRate = category.DepreciationRate,
                LifespanInYears = category.LifespanInYears,
                IsActive = category.IsActive,

            };
            return new Response<CategoryDto>(SubCategoryDto, true, message: "category status updated successfully.");
        }

        public async Task<Response<CategoryDto>> DeleteCategoryAsync(int id, int userId)
        {
            var category = await _context.CategoryMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (category == null)
            {
                return new Response<CategoryDto>(null, false, message: "No category found.");
            }
            category.IsActive = false;
            category.IsDeleted = true;
            category.DeletedBy = userId;
            category.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<CategoryDto>(null, true, message: "category deleted successfully.");
        }
        #endregion

        #region Sub-Category
        public async Task<Response<SubCategoryMasterDto>> CreateSubCategoryAsync(SubCategoryMasterDto category, string userId)
        {
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", category.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", category.Name);
            queryParameters.Add("@Code", category.Code);
            queryParameters.Add("@CategoryId", category.CategoryId);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageSubCategory", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                category.Id = queryParameters.Get<int>("Id");
            }
            return new Response<SubCategoryMasterDto>(category, status == 1, message: message);
        }

        public async Task<Response<List<SubCategoryDto>>> GetSubCategoryAsync()
        {
            // Query the database for non-deleted category
            var subCategory = await (from b in _context.SubCategoryMasters
                                     where !b.IsDeleted
                                     select new SubCategoryDto
                                     {
                                         Id = b.Id,
                                         Name = b.Name,
                                         Code = b.Code,
                                         CategoryId = b.CategoryId,
                                         IsActive = b.IsActive,
                                         DisplayOrder = b.DisplayOrder
                                     }).ToListAsync();

            var message = subCategory.Count != 0 ? $"Number of sub category(s) found: {subCategory.Count}" : "No category found.";

            return new Response<List<SubCategoryDto>>(subCategory, subCategory.Count != 0, message: message);

        }

        public async Task<Response<SubCategoryDto>> UpdateSubCategoryStatusAsync(int id, int userId)
        {
            var category = await _context.SubCategoryMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (category == null)
            {
                return new Response<SubCategoryDto>(null, false, message: "No sub category found.");
            }
            category.IsActive = !category.IsActive;
            category.UpdatedBy = userId;
            category.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var SubCategoryDto = new SubCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Code = category.Code,
                CategoryId = category.CategoryId,
                IsActive = category.IsActive,
            };
            return new Response<SubCategoryDto>(SubCategoryDto, true, message: "sub category status updated successfully.");
        }

        public async Task<Response<SubCategoryDto>> DeleteSubCategoryAsync(int id, int userId)
        {
            var category = await _context.SubCategoryMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (category == null)
            {
                return new Response<SubCategoryDto>(null, false, message: "No sub category found.");
            }
            category.IsActive = false;
            category.IsDeleted = true;
            category.DeletedBy = userId;
            category.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<SubCategoryDto>(null, true, message: "sub category deleted successfully.");
        }

        public async Task<byte[]> ExcelExportAsync()
        {
            var categorys = await _context.CategoryMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new CategoryDto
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
            var worksheet = package.Workbook.Worksheets.Add("Category");

            // Add header row
            worksheet.Cells[1, 1].Value = "Code";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "Is Active";
            worksheet.Cells[1, 4].Value = "Created Date";
            worksheet.Cells["A1:D1"].AutoFilter = true;
            // Add data rows
            for (int i = 0; i < categorys.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = categorys[i].Code; // Code column
                worksheet.Cells[i + 2, 2].Value = categorys[i].Name; // Name column
                worksheet.Cells[i + 2, 3].Value = categorys[i].IsActive ? "Yes" : "No"; // IsActive column
                worksheet.Cells[i + 2, 4].Value = categorys[i].CreatedDate.ToString("dd-MM-yyyy"); // CreatedDate column
                worksheet.Cells[i + 2, 4].Style.Numberformat.Format = "dd-MM-yyyy";
            }

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            // Return the Excel file as a byte array
            return package.GetAsByteArray();
        }

        #endregion
    }
}
