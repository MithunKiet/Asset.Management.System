using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Exports;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Views;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AutoMapper;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Data;
using System.Reflection;
using System.Numerics;

namespace AMS.Service.Repository
{
    public class VendorsService(ApplicationDbContext context, IMapper mapper, IConfiguration config,
        UtilityService utilityService, IdentityContextDto identityContext) : IVendorsService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IdentityContextDto _identityContext = identityContext;

        public async Task<Response<VendorMasterReqDto>> CreateVendorAsync(VendorMasterReqDto vendor, string userId)
        {
            int status = 0; string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", vendor.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", vendor.Name);
            queryParameters.Add("@SAPCode", vendor.SAPCode);
            queryParameters.Add("@StateId", vendor.StateId);
            queryParameters.Add("@Address", vendor.Address);
            queryParameters.Add("@PAN", vendor.PAN);
            queryParameters.Add("@GSTNumber", vendor.GSTNumber);
            queryParameters.Add("@ContactPerson", vendor.ContactPerson);
            queryParameters.Add("@ContactNumber", vendor.ContactNumber);
            queryParameters.Add("@EmailId", vendor.EmailId);
            queryParameters.Add("@IsMSME", vendor.IsMSME);
            queryParameters.Add("@IsAgreement", vendor.IsAgreement);
            queryParameters.Add("@AgreementStartDate", vendor.AgreementStartDate);
            queryParameters.Add("@AgreementEndDate", vendor.AgreementEndDate);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageVendor", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                vendor.Id = queryParameters.Get<int>("Id");
            }
            return new Response<VendorMasterReqDto>(vendor, status == 1, message: message);
        }

        public async Task<Response<List<VendorMasterDto>>> GetActiveVendorsAsync()
        {
            var userDepartment = _context.V_AspNetUsers
                .Where(u => u.Id == _identityContext.UserId)
                .Select(s => s.DepartmentName)
                .FirstOrDefault()?.ToLower() ?? string.Empty;

            // If user belongs to LOGISTICS → return mapped vendors only
            if (userDepartment == "logistics")
            {
                return await GetVendorsByDepartmentAsync(_identityContext.DepartmentId);
            }

            // Otherwise return all active vendors
            return await GetAllActiveVendorsAsync();
        }

        private async Task<Response<List<VendorMasterDto>>> GetAllActiveVendorsAsync()
        {
            // Query the database for non-deleted brand
            var brands = await _context.VendorMasters
                .Where(r => !r.IsDeleted && r.IsActive == true).OrderBy(o => o.Name)
                .Select(r => new VendorMasterDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    SAPCode = r.SAPCode,
                    IsActive = r.IsActive,
                    CreatedDate = r.CreatedDate
                }).ToListAsync();
            var message = brands.Count != 0 ? $"Number of vendor(s) found: {brands.Count}" : "No vendor found.";
            return new Response<List<VendorMasterDto>>(brands, brands.Count != 0, message: message);

        }


        private async Task<Response<List<VendorMasterDto>>> GetVendorsByDepartmentAsync(int departmentId)
        {
            var vendorIds = await _context.VendorDepartmentMappings
                .Where(o => o.DepartmentId == departmentId && !o.IsDeleted && o.IsActive)
                .Select(o => o.VendorId)
                .ToListAsync();

            var vendors = await _context.VendorMasters
                .Where(v => vendorIds.Contains(v.Id) && !v.IsDeleted && v.IsActive)
                .OrderBy(v => v.Name)
                .Select(v => new VendorMasterDto
                {
                    Id = v.Id,
                    Name = v.Name,
                    SAPCode = v.SAPCode,
                    IsActive = v.IsActive,
                    CreatedDate = v.CreatedDate
                })
                .ToListAsync();

            var msg = vendors.Any()
                ? $"Vendor(s) found: {vendors.Count}"
                : "No vendor found.";

            return new Response<List<VendorMasterDto>>(vendors, vendors.Any(), msg);
        }



        public async Task<Response<VendorMasterDto>> UpdateVandorStatusAsync(int id, int userId)
        {
            // ✅ Fetch entity efficiently
            var vendorDb = await _context.VendorMasters.FindAsync(id);

            if (vendorDb == null || vendorDb.IsDeleted)
            {
                return new Response<VendorMasterDto>(null, false, "No model found.");
            }

            // ✅ Toggle status & update metadata
            vendorDb.IsActive = !vendorDb.IsActive;
            vendorDb.UpdatedBy = userId;
            vendorDb.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // ✅ Ensure proper mapping
            var vendorDto = _mapper.Map<VendorMasterDto>(vendorDb);

            return new Response<VendorMasterDto>(vendorDto, true, "Model status updated successfully.");
        }

        public async Task<Response<ModelDto>> DeleteVendorAsync(int id, int userId)
        {
            var vendorDb = await _context.VendorMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (vendorDb == null)
            {
                return new Response<ModelDto>(null, false, message: "No vendor found.");
            }
            vendorDb.IsActive = false;
            vendorDb.IsDeleted = true;
            vendorDb.DeletedBy = userId;
            vendorDb.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<ModelDto>(null, true, message: "model vendor successfully.");
        }

        public async Task<PagedList<VendorMasterDto>> RetrievePaginatedVendorsAsync(VendorMasterParam vendorParams, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);

            vendorParams.PageIndex = Math.Max(vendorParams.PageIndex, 1);
            vendorParams.PageSize = Math.Max(vendorParams.PageSize, 10);

            var query = BuildAssetInventoryQuery(vendorParams, user);

            // Apply dynamic sorting
            if (!string.IsNullOrWhiteSpace(vendorParams.Sort))
            {
                bool isDescending = vendorParams.Sort.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
                string sortColumn = vendorParams.Sort.Split(' ')[0];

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

            return await PagedList<VendorMasterDto>.CreateAsync(query, vendorParams.PageIndex, vendorParams.PageSize);
        }

        private IQueryable<VendorMasterDto> BuildAssetInventoryQuery(VendorMasterParam vendorParams, UserDetailDto user)
        {
            var query = _context.VendorMasters.Where(r => !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(vendorParams.SAPCode))
                query = query.Where(r => r.SAPCode.Contains(vendorParams.SAPCode));

            if (!string.IsNullOrWhiteSpace(vendorParams.Name))
                query = query.Where(r => r.Name.Contains(vendorParams.Name));

            if (!string.IsNullOrWhiteSpace(vendorParams.PAN))
                query = query.Where(r => r.PAN.Contains(vendorParams.PAN));

            if (!string.IsNullOrWhiteSpace(vendorParams.GSTNumber))
                query = query.Where(r => r.GSTNumber.Contains(vendorParams.GSTNumber));

            if (!string.IsNullOrWhiteSpace(vendorParams.ContactPerson))
                query = query.Where(r => r.ContactPerson.Contains(vendorParams.ContactPerson));

            if (!string.IsNullOrWhiteSpace(vendorParams.ContactNumber))
                query = query.Where(r => r.ContactNumber.Contains(vendorParams.ContactNumber));

            if (!string.IsNullOrWhiteSpace(vendorParams.EmailId))
                query = query.Where(r => r.EmailId.Contains(vendorParams.EmailId));

            if (!string.IsNullOrWhiteSpace(vendorParams.Address))
                query = query.Where(r => r.Address.Contains(vendorParams.Address));

            // Efficient join to retrieve StateName without performance issue
            return query.Join(
                _context.StateMasters,
                vendor => vendor.StateId,
                state => state.Id,
                (vendor, state) => new VendorMasterDto
                {
                    Id = vendor.Id,
                    SAPCode = vendor.SAPCode,
                    Name = vendor.Name,
                    PAN = vendor.PAN,
                    GSTNumber = vendor.GSTNumber,
                    ContactPerson = vendor.ContactPerson,
                    ContactNumber = vendor.ContactNumber,
                    EmailId = vendor.EmailId,
                    StateId = vendor.StateId,
                    StateName = state.Name,
                    Address = vendor.Address,
                    IsMSME = vendor.IsMSME,
                    IsAgreement = vendor.IsAgreement,
                    AgreementStartDate=vendor.AgreementStartDate,
                    AgreementEndDate = vendor.AgreementEndDate,
                    DocPath = vendor.DocPath,
                    IsActive = vendor.IsActive,
                    CreatedDate = vendor.CreatedDate
                });
        }

        public async Task<Response<string>> UploadVendorDocsAsync(IFormFile file, int assetInvId, string rootPath, string baseUrl)
        {
            if (file == null || file.Length == 0)
                return new Response<string>(null, false, "Invalid file. Please upload a valid document.");

            var vendorDb = await _context.VendorMasters
                .FirstOrDefaultAsync(x => x.Id == assetInvId);

            if (vendorDb == null)
                return new Response<string>(null, false, "Vendor inventory not found.");


            // Define directory structure
            string folderPath = Path.Combine(rootPath, "documents", "vendors", DateTime.Now.Year.ToString(), DateTime.Now.ToString("MMM"));
            Directory.CreateDirectory(folderPath);

            // Extract file extension safely
            string fileExtension = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(fileExtension))
                return new Response<string>(null, false, "Invalid file type. File must have an extension.");

            // Generate a unique file name
            string fileName = $"vendor_{assetInvId}_{DateTime.Now.Ticks}{fileExtension}";

            // Save the file
            string filePath = Path.Combine(folderPath, fileName);
            await using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Construct file URL
            string fileUrl = $"{baseUrl}documents/vendors/{DateTime.Now.Year}/{DateTime.Now:MMM}/{fileName}";

            // Save changes
            vendorDb.DocPath = fileUrl;
            await _context.SaveChangesAsync();

            return new Response<string>(fileUrl, true, "File uploaded successfully.");

        }

        public async Task<byte[]> ExcelExportAsync(VendorMasterParam vendorParams, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);
            var query = BuildAssetInventoryQuery(vendorParams, user)
                        .OrderByDescending(r => r.Id); // Default sorting

            var vendorDb = await query.ToListAsync();
            if (!vendorDb.Any()) return null; // ✅ Prevent empty Excel file generation

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Vendor Master");

            // ✅ Define headers explicitly to maintain order
            string[] headers = {
                "SAP Code", "Vendor Name", "PAN", "GST", "Address",
                "State Name", "Contact Person", "Contact Number", "Email ID",
                "Is MSME", "Is Agreement","Agreement Start Date", "Agreement End Date", "Doc Path",
                "Is Active", "Created Date"
            };

            // ✅ Insert headers
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cells[1, i + 1];
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.AutoFitColumns();
            }

            // ✅ Insert data manually to ensure correct column order
            int row = 2;
            foreach (var vendor in vendorDb)
            {
                worksheet.Cells[row, 1].Value = vendor.SAPCode;
                worksheet.Cells[row, 2].Value = vendor.Name;
                worksheet.Cells[row, 3].Value = vendor.PAN;
                worksheet.Cells[row, 4].Value = vendor.GSTNumber;
                worksheet.Cells[row, 5].Value = vendor.Address;
                worksheet.Cells[row, 6].Value = vendor.StateName;
                worksheet.Cells[row, 7].Value = vendor.ContactPerson;
                worksheet.Cells[row, 8].Value = vendor.ContactNumber;
                worksheet.Cells[row, 9].Value = vendor.EmailId;
                worksheet.Cells[row, 10].Value = vendor.IsMSME ? "Yes" : "No";
                worksheet.Cells[row, 11].Value = vendor.IsAgreement ? "Yes" : "No";
                worksheet.Cells[row, 12].Value = vendor.AgreementStartDate?.ToString("dd-MM-yyyy") ?? "N/A";
                worksheet.Cells[row, 13].Value = vendor.AgreementEndDate?.ToString("dd-MM-yyyy") ?? "N/A";
                worksheet.Cells[row, 14].Value = vendor.DocPath ?? "N/A";
                worksheet.Cells[row, 15].Value = vendor.IsActive ? "Active" : "Inactive";
                worksheet.Cells[row, 16].Value = vendor.CreatedDate.ToString("dd-MM-yyyy") ?? "N/A";

                row++; // Move to the next row
            }

            if (worksheet.Dimension != null)
            {
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            }

            // ✅ Format Date Columns
            int totalRows = vendorDb.Count + 1; // +1 for headers
            worksheet.Cells[$"L2:L{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Agreement End Date
            worksheet.Cells[$"O2:O{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Created Date

            // ✅ Add Table for better visibility
            if (vendorDb.Count > 0)
            {
                string lastColumn = worksheet.Cells[1, headers.Length].Address[..^1]; // Get last column letter
                string tableRange = $"A1:{lastColumn}{totalRows}";

                var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "VendorMasterTable");
                table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
                table.ShowFilter = true;
            }

            return package.GetAsByteArray();
        }




    }
}
