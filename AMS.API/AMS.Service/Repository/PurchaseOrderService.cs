using AMS.DataAccess.Data;
using AMS.Model.Dto.Request.PurchaseOrder;
using AMS.Model.Dto.ViewDto.PurchaseOrderView;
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
using OfficeOpenXml;
using System.Data;


namespace AMS.Service.Repository
{
    public class PurchaseOrderService(ApplicationDbContext context, IMapper mapper, IConfiguration config, UtilityService utilityService,
        BulkInsertUtility bulkInsertUtility) : IPurchaseOrderService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly BulkInsertUtility _bulkInsertUtility = bulkInsertUtility;


        public async Task<Response<PurchaseOrderReqDto>> CreatePurchaseOrderAsync(PurchaseOrderReqDto purchaseOrderReqDto, string userId)
        {
            try {
                var raw = purchaseOrderReqDto.PurchaseOrderDate;
                var poDateLocal = (raw.Kind == DateTimeKind.Utc ? raw.ToLocalTime() : raw).Date;


                var user = await _utilityService.GetUserByIdAsync(userId);

            int status = 0;
            string message = string.Empty;

            var poDetails = new DataTable();

           // poDetails.Columns.Add("PurchaseOrderNumber", typeof(int));
            poDetails.Columns.Add("AssetOrAccessory", typeof(string));
            poDetails.Columns.Add("Description0", typeof(string));
            poDetails.Columns.Add("Description1", typeof(string));
            poDetails.Columns.Add("UnitPrice", typeof(decimal));
            poDetails.Columns.Add("Quantity", typeof(int));


            foreach (var item in purchaseOrderReqDto.purchaseOrderDetailsDtos)
            {
                poDetails.Rows.Add(item.AssetOrAccessory,item.Description0,item.Description1,item.UnitPrice,item.Quantity);
            }

            var poTermcondition = new DataTable();
            poTermcondition.Columns.Add("Descriptions",typeof(string));

            foreach (var item in purchaseOrderReqDto.purchaseOrderTermAndConditionsDtos)
            {
                poTermcondition.Rows.Add(item.Descriptions);
            }

            var scopeOfWork = new DataTable();
            scopeOfWork.Columns.Add("ScopeOfWork",typeof(string));

            foreach (var item in purchaseOrderReqDto.scopeOfWorkDtos)
            {
                scopeOfWork.Rows.Add(item.ScopeOfWork);
            }



            var queryParameters = new DynamicParameters();
           // queryParameters.Add("@Id", purchaseOrderReqDto.PurchaseOrderNumber, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Id", purchaseOrderReqDto.Id,direction:ParameterDirection.InputOutput);
            queryParameters.Add("@PurchaseOrderDate", poDateLocal, dbType: DbType.Date);
            queryParameters.Add("@VendorId", purchaseOrderReqDto.VendorId);
            queryParameters.Add("@ShippingAddress", purchaseOrderReqDto.ShippingAddress);
            queryParameters.Add("@Reference0", purchaseOrderReqDto.Reference0);
            queryParameters.Add("@Reference1", purchaseOrderReqDto.Reference1);
            queryParameters.Add("@Remark", purchaseOrderReqDto.Remark);
            queryParameters.Add("@CkeditorContent", purchaseOrderReqDto.CkeditorContent);
            queryParameters.Add("@OrderPurchaseCode", purchaseOrderReqDto.OrderPurchaseCode);
            queryParameters.Add("@IsDraft", purchaseOrderReqDto.IsDraft);
            queryParameters.Add("@OrderType", purchaseOrderReqDto.OrderType);
            queryParameters.Add("@OASCode", purchaseOrderReqDto.OASCode);
            queryParameters.Add("@DepartmentId", purchaseOrderReqDto.DepartmentId);
            queryParameters.Add("@Amount", purchaseOrderReqDto.Amount);
            queryParameters.Add("@BillingAddress", purchaseOrderReqDto.BillingAddress);
            queryParameters.Add("@IsHeader", purchaseOrderReqDto.IsHeader);
            queryParameters.Add("@IsFooter", purchaseOrderReqDto.IsFooter);
            queryParameters.Add("@Status", purchaseOrderReqDto.Status);
            queryParameters.Add("@CreatedBy", user.Id);

            queryParameters.Add("@PODetails", poDetails.AsTableValuedParameter("TTPurchaseOrderDetails"));
            queryParameters.Add("@POTermCondition", poTermcondition.AsTableValuedParameter("TTPOTermCondition"));
            queryParameters.Add("@ScopeOfWork", scopeOfWork.AsTableValuedParameter("TTScopeOfWork"));
               


                using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(
                    sql: "SP_CreatePurchaseOrder",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure
                );
                 purchaseOrderReqDto.Id = queryParameters.Get<int>("@Id");
                    // status = queryParameters.Get<int>("@Status");
                    //  message = queryParameters.Get<string>("@Message");
                    //software.Id = queryParameters.Get<int>("@Id");
                }
            return new Response<PurchaseOrderReqDto>(purchaseOrderReqDto, true, message: message);
            }
            catch (Exception ex)
            {
                
                return new Response<PurchaseOrderReqDto>(null, false, "Error: " + ex.Message);
            }
        }

        public async Task<PagedList<ViewPurchaseOrderDto>> RetrievePaginatedPurchaseOrderAsync(PurchaseOrderParams purchaseOrderParams)
        {
            purchaseOrderParams.PageIndex = purchaseOrderParams.PageIndex > 0 ? purchaseOrderParams.PageIndex : 1;
            purchaseOrderParams.PageSize = purchaseOrderParams.PageSize > 0 ? purchaseOrderParams.PageSize : 10;

               var query = _context.V_UserPurchaseOrder
              .Where(r => r.IsActive  && !r.IsDeleted &&
                   (string.IsNullOrWhiteSpace(purchaseOrderParams.ShippingAddress) || r.ShippingAddress.Contains(purchaseOrderParams.ShippingAddress)) &&
                   (string.IsNullOrWhiteSpace(purchaseOrderParams.Reference0) || r.Reference0.Contains(purchaseOrderParams.Reference0)) &&
                   (string.IsNullOrWhiteSpace(purchaseOrderParams.Reference1) || r.Reference1.Contains(purchaseOrderParams.Reference1)) &&
                   (string.IsNullOrWhiteSpace(purchaseOrderParams.Remark) || r.Remark.Contains(purchaseOrderParams.Remark)) &&
                   (string.IsNullOrWhiteSpace(purchaseOrderParams.OASCode) || r.OASCode.Contains(purchaseOrderParams.OASCode)) &&
                   (string.IsNullOrWhiteSpace(purchaseOrderParams.BillingAddress) || r.BillingAddress.Contains(purchaseOrderParams.BillingAddress)) &&
                   (string.IsNullOrWhiteSpace(purchaseOrderParams.DepartmentName) || r.DepartmentName.Contains(purchaseOrderParams.DepartmentName)) &&
                   (string.IsNullOrWhiteSpace(purchaseOrderParams.VendorName) || r.VendorName.Contains(purchaseOrderParams.VendorName)) &&
                   (string.IsNullOrWhiteSpace(purchaseOrderParams.OrderTypeName) || r.OrderTypeName.Contains(purchaseOrderParams.OrderTypeName)) &&
                   (string.IsNullOrWhiteSpace(purchaseOrderParams.orderPurchaseCode) || r.orderPurchaseCode.Contains(purchaseOrderParams.orderPurchaseCode)) &&
                   (string.IsNullOrWhiteSpace(purchaseOrderParams.amount) || r.Amount.Contains(purchaseOrderParams.amount)) &&
                   (string.IsNullOrWhiteSpace(purchaseOrderParams.Status) || r.Amount.Contains(purchaseOrderParams.Status))

              );

            // Apply sorting

            query = purchaseOrderParams.Sort?.ToLower() switch
            {
                "adminassetcode" => query.OrderBy(r => r.orderPurchaseCode),
                "systemcode" => query.OrderBy(r => r.OrderType),
                "sapcode" => query.OrderBy(r => r.OASCode),
                _ => query.OrderByDescending(r => r.Id) // Default sort
            };

            var purchaseOrderDto = query.Select(r => new ViewPurchaseOrderDto
            {
                Id = r.Id,
                PurchaseOrderDate = r.PurchaseOrderDate,
                VendorId = r.VendorId,
                ShippingAddress = r.ShippingAddress,
                PurchaseOrderNumber = r.PurchaseOrderNumber,
                Reference0=r.Reference0,
                Reference1 = r.Reference1,  
                Remark = r.Remark,
                OrderType = r.OrderType,
                OASCode = r.OASCode,
                DepartmentId =r.DepartmentId,
                BillingAddress=r.BillingAddress,
                IsActive = r.IsActive,
                OASFile=r.OASFile,
                DepartmentName =r.DepartmentName,
                VendorName =r.VendorName,
                OrderTypeName = r.OrderTypeName,
                orderPurchaseCode=r.orderPurchaseCode,
                Amount=r.Amount,
                Status=r.Status
            });

            return await PagedList<ViewPurchaseOrderDto>.CreateAsync(purchaseOrderDto, purchaseOrderParams.PageIndex, purchaseOrderParams.PageSize);
        }

        public async Task<Response<List<PurchaseOrderTypeDto>>> GetOrderTypeAsync()
        {
            var purchaseOrderTypes = await (from b in _context.PurchaseOrderTypes
                                     where !b.IsDeleted
                                     select new PurchaseOrderTypeDto
                                     {
                                         Id = b.Id,
                                         Name = b.Name,
                                         Code = b.Code,
                                         IsActive = b.IsActive,
                                         DisplayOrder = b.DisplayOrder,
                                         CreatedDate = b.CreatedDate
                                     }).ToListAsync();

            var message = purchaseOrderTypes.Count != 0 ? $"Number of purchase Order Type(s) found: {purchaseOrderTypes.Count}" : "No purchase Order Type found.";

            return new Response<List<PurchaseOrderTypeDto>>(purchaseOrderTypes, purchaseOrderTypes.Count != 0, message: message);
        }

        public async Task<Response<PurchaseOrderReqDto>> GetPODetalsByIdAsync(int id)
        {
            // Get the Purchase Order Header by Id
            var header = await _context.PurchaseOrderHeaders.FirstOrDefaultAsync(r => r.Id == id);

            if (header == null)
            {
                return new Response<PurchaseOrderReqDto>(null, false, "Purchase Order not found.");
            }

            // Create DTO and populate data
            var purchaseOrderReqDto = new PurchaseOrderReqDto
            {
                // Assuming you have a mapping or manual assignment
                Id = header.Id,
                PurchaseOrderDate = header.PurchaseOrderDate,
                VendorId = header.VendorId,
                ShippingAddress = header.ShippingAddress,
               // PurchaseOrderNumber = header.PurchaseOrderNumber,
                Reference0 = header.Reference0,
                Reference1 = header.Reference1,
                Remark = header.Remark,
                OrderType = header.OrderType,
                OASCode = header.OASCode,
                OrderPurchaseCode = header.OrderPurchaseCode,
                DepartmentId = header.DepartmentId,
                BillingAddress = header.BillingAddress,
                CkeditorContent = header.CKeditorContent,
                IsActive = header.IsActive,
                IsHeader=header.IsHeader,
                IsFooter=header.IsFooter,
                Status=header.Status
               
            };


            purchaseOrderReqDto.purchaseOrderDetailsDtos = await _context.PurchaseOrderDetails
             .Where(r => r.PurchaseOrderId == id)
             .Select(r => new PurchaseOrderDetailsDto
             {
                 Id = r.Id,
                 PurchaseOrderId = r.PurchaseOrderId,
                 Quantity = r.Quantity,
                 Description0=r.Description0,
                 Description1 = r.Description1, 
                 UnitPrice = r.UnitPrice, 
                 AssetOrAccessory = r.AssetOrAccessory,
             })
             .ToListAsync();

            purchaseOrderReqDto.purchaseOrderTermAndConditionsDtos = await _context.PurchaseOrderTermAndConditions
            .Where(r => r.PurchaseOrderId == id)
            .Select(r => new PurchaseOrderTermAndConditionsDto
            {
                Id = r.ID,
                PurchaseOrderId = r.PurchaseOrderId,
                Descriptions = r.Descriptions,
                
            })
            .ToListAsync();

            purchaseOrderReqDto.scopeOfWorkDtos = await _context.PurchaseOrderScopeOfWork
           .Where(r => r.PurchaseOrderId == id)
           .Select(r => new ScopeOfWorkDto
           {
               Id = r.ID,
               PurchaseOrderId = r.PurchaseOrderId,
               ScopeOfWork = r.ScopeOfWork,
           })
           .ToListAsync();

            return new Response<PurchaseOrderReqDto>(purchaseOrderReqDto, true, "Purchase Order details retrieved successfully.");
        }

        public async Task<Response<PurchaseOrderReqDto>> DeletePurchaseOrderAsync(int id)
        {
            var purchaseOrderHeader = await _context.PurchaseOrderHeaders.FirstOrDefaultAsync(r => r.Id == id);
            if (purchaseOrderHeader == null)
            {
                return new Response<PurchaseOrderReqDto>(null, false, message: "Purchase Order found.");
            }

            // Soft delete the header
            purchaseOrderHeader.IsDeleted = true;

            // Fetch and soft delete related details
            var purchaseOrderDetails = await _context.PurchaseOrderDetails
                .Where(r => r.PurchaseOrderId == id)
                .ToListAsync();

            if (purchaseOrderDetails == null)
            {
                return new Response<PurchaseOrderReqDto>(null, false, message: "Purchase Order Details found.");
            }
            foreach (var detail in purchaseOrderDetails)
            {
                detail.IsDeleted = true;
            }

            var termsAndConditions = await _context.PurchaseOrderTermAndConditions
                .Where(r => r.PurchaseOrderId == id)
                .ToListAsync();

            if (termsAndConditions == null)
            {
                return new Response<PurchaseOrderReqDto>(null, false, message: " Purchase Order terms And Conditions not found.");
            }

            foreach (var term in termsAndConditions)
            {
                term.IsDeleted = true;
            }

            var scopeOfWorks = await _context.PurchaseOrderScopeOfWork
                .Where(r => r.PurchaseOrderId == id)
                .ToListAsync();

            if (scopeOfWorks == null)
            {
                return new Response<PurchaseOrderReqDto>(null, false, message: " Purchase Order Scope Of Works not found.");
            }


            foreach (var scope in scopeOfWorks)
            {
                scope.IsDeleted = true;
            }

            // Commit all changes in a single call
            await _context.SaveChangesAsync();

            return new Response<PurchaseOrderReqDto>(null, true, message: "Purchase order deleted successfully.");
        }

        public async Task<Response<string>> fatchPurchaseOrderCodeAsync(int orderId, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return new Response<string>(null, false, "User not found.");
            }

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@OrganizationId", user.OrganizationId);
            //queryParameters.Add("@DepartmentId", user.DepartmentId);
            queryParameters.Add("@OrderType", orderId);
            queryParameters.Add("@GeneratedCode", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            await connection.ExecuteAsync("SP_GeneratePurchaseSerailNumber", queryParameters, commandType: CommandType.StoredProcedure);

            var departmentAssetCode = queryParameters.Get<string>("@GeneratedCode");

            bool isSuccess = !string.IsNullOrEmpty(departmentAssetCode);
            return new Response<string>(departmentAssetCode, isSuccess, isSuccess ? "Success" : "No asset code found.");
        }


        public async Task<byte[]> ExcelExportAsync()
        {
            var orders = await _context.V_UserPurchaseOrder
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.Id)
                .ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Purchase Orders");

            // Header Row
            worksheet.Cells[1, 1].Value = "PO Number";
            worksheet.Cells[1, 2].Value = "PO Date";
            worksheet.Cells[1, 3].Value = "Vendor Name";
            worksheet.Cells[1, 4].Value = "Department";
            worksheet.Cells[1, 5].Value = "Order Type";
            worksheet.Cells[1, 6].Value = "OAS Code";
            worksheet.Cells[1, 7].Value = "Amount";
            worksheet.Cells[1, 8].Value = "Shipping Address";
            worksheet.Cells[1, 9].Value = "Billing Address";
            worksheet.Cells[1, 10].Value = "Subject";
            worksheet.Cells[1, 11].Value = "Detail";
            worksheet.Cells[1, 12].Value = "Remark";
            worksheet.Cells[1, 13].Value = "Is Active";

            worksheet.Cells["A1:M1"].Style.Font.Bold = true;
            worksheet.Cells["A1:M1"].AutoFilter = true;

            // Data Rows
            for (int i = 0; i < orders.Count; i++)
            {
                var row = i + 2;
                var po = orders[i];

                worksheet.Cells[row, 1].Value = po.orderPurchaseCode;
                worksheet.Cells[row, 2].Value = po.PurchaseOrderDate.ToString("dd-MM-yyyy");
                worksheet.Cells[row, 3].Value = po.VendorName;
                worksheet.Cells[row, 4].Value = po.DepartmentName;
                worksheet.Cells[row, 5].Value = po.OrderTypeName;
                worksheet.Cells[row, 6].Value = po.OASCode;
                worksheet.Cells[row, 7].Value = po.Amount;
                worksheet.Cells[row, 8].Value = po.ShippingAddress;
                worksheet.Cells[row, 9].Value = po.BillingAddress;
                worksheet.Cells[row, 10].Value = po.Reference0;
                worksheet.Cells[row, 11].Value = po.Reference1;
                worksheet.Cells[row, 12].Value = po.Remark;
                worksheet.Cells[row, 13].Value = po.IsActive ? "Yes" : "No";
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            return package.GetAsByteArray();
        }

        public async Task<Response<string>> UploadOASDocsAsync(IFormFile file, int purchaseorderId, string rootPath, string baseUrl)
        {
            if (file == null || file.Length == 0)
                return new Response<string>(null, false, "Invalid file. Please upload a valid document.");

            var purchaseorder = await _context.PurchaseOrderHeaders
                .FirstOrDefaultAsync(x => x.Id == purchaseorderId);

            if (purchaseorder == null)
                return new Response<string>(null, false, "Purchase Order not found.");


            // Define directory structure
            string folderPath = Path.Combine(rootPath, "documents", "purchaseorder", DateTime.Now.Year.ToString(), DateTime.Now.ToString("MMM"));
            Directory.CreateDirectory(folderPath);

            // Extract file extension safely
            string fileExtension = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(fileExtension))
                return new Response<string>(null, false, "Invalid file type. File must have an extension.");

            // Generate a unique file name
            string fileName = $"oas_{purchaseorderId}_{DateTime.Now.Ticks}{fileExtension}";

            // Save the file
            string filePath = Path.Combine(folderPath, fileName);
            await using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Construct file URL
            string fileUrl = $"{baseUrl}documents/purchaseorder/{DateTime.Now.Year}/{DateTime.Now:MMM}/{fileName}";

            // Save changes
            purchaseorder.OASFile = fileUrl;
            await _context.SaveChangesAsync();

            return new Response<string>(fileUrl, true, "File uploaded successfully.");

        }

    }
}
