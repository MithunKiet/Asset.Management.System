using AMS.DataAccess.Data;
using AMS.Model.Dto.MappingDto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Dto;
using AMS.Model.Entities.Mapping;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AutoMapper;
using Dapper;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository
{
    public class DesignationService(ApplicationDbContext context, IConfiguration config) : IDesignationService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IConfiguration _config = config;
        private readonly IDbConnection _db = new SqlConnection(config.GetConnectionString("DefaultConnection"));


        public async Task<Response<DesignationMasterDto>> CreateDesignationAsync(DesignationMasterDto designation, string userId)
        {
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", designation.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", designation.Name);
            queryParameters.Add("@Code", designation.Code);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var results = await _db.ExecuteAsync(sql: "SP_ManageDesignation", param: queryParameters, commandType: CommandType.StoredProcedure);
            status = queryParameters.Get<int>("Status");
            message = queryParameters.Get<string>("Message");
            designation.Id = queryParameters.Get<int>("Id");

            return new Response<DesignationMasterDto>(designation, status == 1, message: message);
        }

        public async Task<Response<List<DesignationDto>>> GetDesignationAsync()
        {
            // Query the database for non-deleted designation
            var designations = await (from b in _context.DesignationMasters
                                      where !b.IsDeleted
                                      select new DesignationDto
                                      {
                                          Id = b.Id,
                                          Name = b.Name,
                                          Code = b.Code,
                                          IsActive = b.IsActive,
                                          DisplayOrder = b.DisplayOrder
                                      }).ToListAsync();

            var message = designations.Count != 0 ? $"Number of designation(s) found: {designations.Count}" : "No designation found.";
            return new Response<List<DesignationDto>>(designations, designations.Count != 0, message: message);
        }

        public async Task<Response<DesignationDto>> UpdateDesignationStatusAsync(int id, int userId)
        {
            var designation = await _context.DesignationMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (designation == null)
            {
                return new Response<DesignationDto>(null, false, message: "No designation found.");
            }
            designation.IsActive = !designation.IsActive;
            designation.UpdatedBy = userId;
            designation.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var DesignationDto = new DesignationDto
            {
                Id = designation.Id,
                Name = designation.Name,
                IsActive = designation.IsActive,

            };
            return new Response<DesignationDto>(DesignationDto, true, message: "designation status updated successfully.");
        }

        public async Task<Response<DesignationDto>> DeleteDesignationAsync(int id, int userId)
        {
            var designation = await _context.DesignationMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (designation == null)
            {
                return new Response<DesignationDto>(null, false, message: "No designation found.");
            }
            designation.IsActive = false;
            designation.IsDeleted = true;
            designation.DeletedBy = userId;
            designation.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<DesignationDto>(null, true, message: "designation deleted successfully.");
        }

        public async Task<byte[]> ExcelExportAsync()
        {
            var designation = await _context.DesignationMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new DesignationDto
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
            var worksheet = package.Workbook.Worksheets.Add("Designation");

            // Add header row
            worksheet.Cells[1, 1].Value = "Code";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "Is Active";
            worksheet.Cells[1, 4].Value = "Created Date";
            worksheet.Cells["A1:D1"].AutoFilter = true;
            // Add data rows
            for (int i = 0; i < designation.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = designation[i].Code; // Code column
                worksheet.Cells[i + 2, 2].Value = designation[i].Name; // Name column
                worksheet.Cells[i + 2, 3].Value = designation[i].IsActive ? "Yes" : "No"; // IsActive column
                worksheet.Cells[i + 2, 4].Value = designation[i].CreatedDate.ToString("dd-MM-yyyy"); // CreatedDate column
                worksheet.Cells[i + 2, 4].Style.Numberformat.Format = "dd-MM-yyyy";
            }

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            // Return the Excel file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<PagedList<DesignationDto>> RetrievePaginatedDesignationsAsync(BrandParams designationsParams)
        {
            designationsParams.PageIndex = designationsParams.PageIndex > 0 ? designationsParams.PageIndex : 1;
            designationsParams.PageSize = designationsParams.PageSize > 0 ? designationsParams.PageSize : 10;

            // Construct the base query with filters applied directly
            var query = _context.DesignationMasters
                .Where(r => !r.IsDeleted &&
                    (string.IsNullOrWhiteSpace(designationsParams.Name) || r.Name.Contains(designationsParams.Name)) &&
                    (string.IsNullOrWhiteSpace(designationsParams.Code) || r.Code.Contains(designationsParams.Code)));

            // Apply sorting based on the Sort parameter, with a default fallback
            query = designationsParams.Sort?.ToLower() switch
            {
                "name" => query.OrderBy(r => r.Name),
                "code" => query.OrderBy(r => r.Code),
                "createddate" => query.OrderBy(r => r.CreatedDate),
                _ => query.OrderBy(r => r.DisplayOrder) // Default sort
            };

            // Project directly to DesignationDto to minimize data transfer
            var designationDtoQuery = query.Select(r => new DesignationDto
            {
                Id = r.Id,
                Name = r.Name,
                Code = r.Code,
                IsActive = r.IsActive,
                DisplayOrder = r.DisplayOrder,
                CreatedDate = r.CreatedDate
            });

            // Use the PagedList.CreateAsync method for pagination
            return await PagedList<DesignationDto>.CreateAsync(
                designationDtoQuery,
                designationsParams.PageIndex,
                designationsParams.PageSize
            );

        }

        //public async Task<Response<DesignationDepartmentMapping>> CreateDesignationDepartmentMappingAsync(IEnumerable<DesignationDepartmentRequestDto> designationDepartmentRequestDto)
        //{
        //    if (designationDepartmentRequestDto is null)
        //        return new Response<DesignationDepartmentMapping>(null, false, "Invalid request: location branch request cannot be null.");

        //    var existingMapping = await _context.designationDepartmentMappings
        //        .AsNoTracking()
        //        .FirstOrDefaultAsync(ab => ab.DesignationId == designationDepartmentRequestDto.DesignationId && ab.DepartmentId == designationDepartmentRequestDto.DepartmentId);

        //    if (existingMapping is not null)
        //        return new Response<DesignationDepartmentMapping>(existingMapping, false, "location has already been mapped to selected branch");

        //    var newMapping = new DesignationDepartmentMapping { DesignationId = designationDepartmentRequestDto.DesignationId, DepartmentId = designationDepartmentRequestDto.DepartmentId };
        //    await _context.designationDepartmentMappings.AddAsync(newMapping);
        //    await _context.SaveChangesAsync();

        //    return new Response<DesignationDepartmentMapping>(newMapping, true, "The location branch mapping has been created successfully.");
        //}

        //public async Task<Response<object>> CreateDesignationDepartmentMappingAsync(IEnumerable<DesignationDepartmentRequestDto> designationDepartmentRequestDto)
        //{
        //    if (designationDepartmentRequestDto == null || !designationDepartmentRequestDto.Any())
        //        return new Response<object>(null, false, "Invalid request: mapping list cannot be null or empty.");

        //    var newMappings = new List<DesignationDepartmentMapping>();
        //    var alreadyMapped = new List<DesignationDepartmentRequestDto>();

        //    foreach (var dto in designationDepartmentRequestDto)
        //    {
        //        bool exists = await _context.designationDepartmentMappings
        //            .AsNoTracking()
        //            .AnyAsync(m => m.DesignationId == dto.DesignationId && m.DepartmentId == dto.DepartmentId);

        //        if (!exists)
        //        {
        //            var mapping = new DesignationDepartmentMapping
        //            {
        //                DesignationId = dto.DesignationId,
        //                DepartmentId = dto.DepartmentId
        //            };
        //            newMappings.Add(mapping);
        //            await _context.designationDepartmentMappings.AddAsync(mapping);
        //        }
        //        else
        //        {
        //            alreadyMapped.Add(dto);
        //        }
        //    }

        //    if (newMappings.Any())
        //        try
        //        {
        //            await _context.SaveChangesAsync();

        //        }
        //        catch (Exception ex)
        //        {

        //            throw;
        //        }

        //    string message;
        //    if (alreadyMapped.Any() && newMappings.Any())
        //        message = $"Some mappings were skipped as they already exist. Total created: {newMappings.Count}, Skipped: {alreadyMapped.Count}.";
        //    else if (alreadyMapped.Any())
        //        message = "All mappings already exist. Nothing was created.";
        //    else
        //        message = "All mappings created successfully.";

        //    return new Response<object>(null, true, message);
        //}
        public async Task<Response<object>> CreateDesignationDepartmentMappingAsync(IEnumerable<DesignationDepartmentRequestDto> designationDepartmentRequestDto)
        {
            if (designationDepartmentRequestDto == null || !designationDepartmentRequestDto.Any())
                return new Response<object>(null, false, "Invalid request: mapping list cannot be null or empty.");

            // Get departmentId from the first item (all should be same)
            int departmentId = designationDepartmentRequestDto.First().DepartmentId;

            // Delete all existing mappings for this department
            var existingMappings = _context.DesignationDepartmentMappings
                .Where(m => m.DepartmentId == departmentId);

            _context.DesignationDepartmentMappings.RemoveRange(existingMappings);

            // Insert new mappings
            var newMappings = designationDepartmentRequestDto
                .DistinctBy(x => x.DesignationId) // requires System.Linq
                .Select(dto => new DesignationDepartmentMapping
                {
                    DesignationId = dto.DesignationId,
                    DepartmentId = dto.DepartmentId
                }).ToList();

            await _context.DesignationDepartmentMappings.AddRangeAsync(newMappings);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return new Response<object>(null, false, $"Error saving mappings: {ex.Message}");
            }

            return new Response<object>(null, true, $"All mappings for DepartmentId {departmentId} were replaced successfully. Total added: {newMappings.Count}");
        }



        public async Task<byte[]> ExcelExportMappingAsync()
        {

            var designationDepartmentdata = await context.DesignationDepartmentMappings
                 .Join(context.DesignationMasters, ddm => ddm.DesignationId, dm => dm.Id, (ddm, dm) => new { ddm, dm })
                 .Join(context.DepartmentMasters, temp => temp.ddm.DepartmentId, d => d.Id, (temp, d) => new DesignationDepartmentRequestDto
                 {
                     DesignationName = temp.dm.Name,
                     DepartmentName = d.Name
                 }).ToListAsync();




            // Create an Excel package
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("DesignationDepartmentMapping");

            // Add header row
            worksheet.Cells[1, 1].Value = "DesignationName";
            worksheet.Cells[1, 2].Value = "DepartmentName";
            // worksheet.Cells[1, 3].Value = "Is Active";
            // worksheet.Cells[1, 4].Value = "Created Date";
            worksheet.Cells["A1:D1"].AutoFilter = true;
            // Add data rows
            for (int i = 0; i < designationDepartmentdata.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = designationDepartmentdata[i].DesignationName; // Code column
                worksheet.Cells[i + 2, 2].Value = designationDepartmentdata[i].DepartmentName; // Name column
                worksheet.Cells[i + 2, 4].Style.Numberformat.Format = "dd-MM-yyyy";
            }

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            // Return the Excel file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<PagedList<DesignationDepartmentMappingNameOnlyDto>> RetrievePaginatedDepartmentDesignationsAsync(DesignationDepartmentParam designationDepartmentParam)
        {
            designationDepartmentParam.PageIndex = designationDepartmentParam.PageIndex > 0 ? designationDepartmentParam.PageIndex : 1;
            designationDepartmentParam.PageSize = designationDepartmentParam.PageSize > 0 ? designationDepartmentParam.PageSize : 10;

            // Construct the base query with filters applied directly
            var query = _context.V_DepartmentDesignationMapping
                .Where(r =>
                    (string.IsNullOrWhiteSpace(designationDepartmentParam.DepartmentName) || r.DepartmentName.Contains(designationDepartmentParam.DepartmentName)) &&
                    (string.IsNullOrWhiteSpace(designationDepartmentParam.DesignationName) || r.DesignationName.Contains(designationDepartmentParam.DesignationName)));

            // Apply sorting based on the Sort parameter, with a default fallback
            query = designationDepartmentParam.Sort?.ToLower() switch
            {
                "name" => query.OrderBy(r => r.DepartmentName),
                "code" => query.OrderBy(r => r.DesignationName),
                _ => query.OrderBy(r => r.DepartmentName) // Default sort
            };

            // Project directly to DesignationDto to minimize data transfer
            var designationDtoQuery = query.Select(r => new DesignationDepartmentMappingNameOnlyDto
            {

                DesignationName = r.DesignationName,
                DepartmentName = r.DepartmentName,


            });

            // Use the PagedList.CreateAsync method for pagination
            return await PagedList<DesignationDepartmentMappingNameOnlyDto>.CreateAsync(
                designationDtoQuery,
                designationDepartmentParam.PageIndex,
                designationDepartmentParam.PageSize
            );

        }

        public async Task<Response<List<DesignationDepartmentMappingDto>>> GetMappedDesignationsByDepartmentAsync(int departmentId)
        {
            const string procedureName = "SP_GetDesignationsMappedToDepartment";
            var parameters = new DynamicParameters();
            parameters.Add("@DepartmentId", departmentId);
            var result = (await _db.QueryAsync<DesignationDepartmentMappingDto>(
                    procedureName,
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).ToList();
            return new Response<List<DesignationDepartmentMappingDto>>(result, 1 == 1, message: "Data fetched successfully.");
        }

    }
}
