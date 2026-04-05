using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Entities.Logistics.Disposal;
using AMS.Model.Response;
using AMS.Service.IRepository.Logistics;
using AMS.Service.Notifications.Logistics;
using Dapper;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Linq;

namespace AMS.Service.Repository.Logistics
{
    public class AssetDisposalService(IConfiguration config, IdentityContextDto identityContext, DisposalEmailNotifier emailNotifier,
        ApplicationDbContext context, ILogger<AssetDisposalService> logger) : IAssetDisposalService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IConfiguration _config = config;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly DisposalEmailNotifier _emailNotifier = emailNotifier;
        private readonly ILogger<AssetDisposalService> _logger = logger;

        #region 🔒 Private Methods
        private async Task<Response<bool>> SaveQuotationDocumentsAsync(List<AssetDisposalItemMetaData> assetDisposalItems, string appBaseUrl, IFormFileCollection files)
        {
            if (assetDisposalItems == null || !assetDisposalItems.Any())
                return new Response<bool>(false, false, "No disposal items provided.");

            if (files == null || files.Count == 0)
                return new Response<bool>(false, false, "No files uploaded.");

            // 🔹 Base folder: /wwwroot/uploads/disposal/quotation
            var uploadRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "disposal", "quotation");
            if (!Directory.Exists(uploadRoot))
                Directory.CreateDirectory(uploadRoot);

            var documentsToAdd = new List<AssetDisposalQuotationDocument>();

            var disposalDetailIds = assetDisposalItems
                .Select(o => (long)o.Id).Distinct().ToList();

            var headerIds = await _context.V_AssetDisposalRequestDetails
                .Where(x => disposalDetailIds.Contains(x.Id)).Select(o => o.HeaderId).ToListAsync();



            var headers = await _context.V_AssetDisposalRequestHeaders
                .Where(x => headerIds.Contains(x.Id)).ToListAsync();




            foreach (var header in headers)
            {
                if (header == null)
                    return new Response<bool>(false, false, $"Invalid disposal item ID: {header.Id}");

                // Optional subfolder for each header
                var headerFolder = Path.Combine(uploadRoot, $"Header_{header.Id}");
                if (!Directory.Exists(headerFolder))
                    Directory.CreateDirectory(headerFolder);

                foreach (var file in files)
                {
                    var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var physicalPath = Path.Combine(headerFolder, uniqueFileName);
                    var relativePath = $"/uploads/disposal/quotation/Header_{header.Id}/{uniqueFileName}";

                    await using var stream = new FileStream(physicalPath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    var document = new AssetDisposalQuotationDocument
                    {
                        HeaderId = header.Id,
                        DocumentType = Path.GetExtension(file.FileName),
                        FileName = file.FileName,
                        BaseApiUrl = appBaseUrl,
                        FilePath = relativePath,
                        CreatedBy = _identityContext.UserId,
                        CreatedDate = DateTime.Now,
                        IsActive = true,
                        IsDeleted = false
                    };

                    documentsToAdd.Add(document);
                }
            }

            await _context.AssetDisposalQuotationDocuments.AddRangeAsync(documentsToAdd);
            await _context.SaveChangesAsync();

            return new Response<bool>(true, true, "Quotation documents uploaded successfully.");
        }

        private async Task<Response<bool>> SaveFIAcknowledgementDocumentsAsync(List<AssetDisposalItemMetaData> assetDisposalItems, string appBaseUrl, IFormFileCollection files)
        {
            if (assetDisposalItems == null || !assetDisposalItems.Any())
                return new Response<bool>(false, false, "No disposal items provided.");

            if (files == null || files.Count == 0)
                return new Response<bool>(false, false, "No files uploaded.");

            // 🔹 Base folder: /wwwroot/uploads/disposal/quotation
            var uploadRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "disposal", "fiacknowledgement");
            if (!Directory.Exists(uploadRoot))
                Directory.CreateDirectory(uploadRoot);

            var documentsToAdd = new List<AssetDisposalFIAcknowledgeDocument>();

            var disposalDetailIds = assetDisposalItems
                .Select(o => (long)o.Id).Distinct().ToList();

            var headerIds = await _context.V_AssetDisposalRequestDetails
                .Where(x => disposalDetailIds.Contains(x.Id)).Select(o => o.HeaderId).ToListAsync();



            var headers = await _context.V_AssetDisposalRequestHeaders
                .Where(x => headerIds.Contains(x.Id)).ToListAsync();




            foreach (var header in headers)
            {
                if (header == null)
                    return new Response<bool>(false, false, $"Invalid disposal item ID: {header.Id}");

                // Optional subfolder for each header
                var headerFolder = Path.Combine(uploadRoot, $"Header_{header.Id}");
                if (!Directory.Exists(headerFolder))
                    Directory.CreateDirectory(headerFolder);

                foreach (var file in files)
                {
                    var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var physicalPath = Path.Combine(headerFolder, uniqueFileName);
                    var relativePath = $"/uploads/disposal/fiacknowledgement/Header_{header.Id}/{uniqueFileName}";

                    await using var stream = new FileStream(physicalPath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    var document = new AssetDisposalFIAcknowledgeDocument
                    {
                        HeaderId = header.Id,
                        DocumentType = Path.GetExtension(file.FileName),
                        FileName = file.FileName,
                        BaseApiUrl = appBaseUrl,
                        FilePath = relativePath,
                        CreatedBy = _identityContext.UserId,
                        CreatedDate = DateTime.Now,
                        IsActive = true,
                        IsDeleted = false
                    };

                    documentsToAdd.Add(document);
                }
            }

            await _context.AssetDisposalFIAcknowledgeDocuments.AddRangeAsync(documentsToAdd);
            await _context.SaveChangesAsync();

            return new Response<bool>(true, true, "FIAcknowledge documents uploaded successfully.");
        }
        private async Task<Response<bool>> SaveDisposalDocumentsAsync(string requestNumber, string appBaseUrl, IFormFileCollection files)
        {
            if (files == null || files.Count == 0)
                return new Response<bool>(false, false, "No files uploaded.");

            try
            {

                var header = await _context.AssetDisposalRequestHeaders
                    .FirstOrDefaultAsync(x => x.RequestNumber == requestNumber);
                var wwwRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var uploadRoot = Path.Combine(wwwRootPath, "uploads", "disposal",$"Header_{header.Id}");

                if (!Directory.Exists(uploadRoot))
                    Directory.CreateDirectory(uploadRoot);


                if (header == null)
                    return new Response<bool>(false, false, $"Invalid RequestNumber: {requestNumber}");

                foreach (var file in files)
                {
                    var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                    var physicalPath = Path.Combine(uploadRoot, uniqueFileName);
                    var relativePath = $"/uploads/disposal/Header_{header.Id}/{uniqueFileName}";

                    await using (var stream = new FileStream(physicalPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var document = new AssetDisposalDocument
                    {
                        HeaderId = header.Id,
                        DocumentType = Path.GetExtension(file.FileName),
                        FileName = file.FileName,
                        BaseApiUrl = appBaseUrl,
                        FilePath = relativePath,
                        CreatedBy = _identityContext.UserId,
                        CreatedDate = DateTime.Now,
                        Remarks = null
                    };
                    await _context.AssetDisposalDocuments.AddAsync(document);
                }
                await _context.SaveChangesAsync();
                return new Response<bool>(true, true, "Documents uploaded successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while saving disposal documents via EF");
                return new Response<bool>(false, false, "Error saving documents.");
            }
        }
        #endregion


        #region 🧩 For BLM
        public async Task<Response<List<DisposalRequestResultDto>>> ExecuteManageDisposalRequestAsync(DisposalDetailsRequestDto requests)
        {
            if (requests == null || requests.MetaData == null || !requests.MetaData.Any())
                return new Response<List<DisposalRequestResultDto>>(null, false, "No disposal items provided.");

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));
            detailsTable.Columns.Add("AssetInventoryId", typeof(int));
            detailsTable.Columns.Add("Remarks", typeof(string));

            foreach (var detail in requests.MetaData)
                detailsTable.Rows.Add(detail.Id, detail.AssetInventoryId, detail.Remarks ?? string.Empty);

            // 🧩 Use EF’s connection
            var connection = (SqlConnection)_context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                // 🧩 Start EF transaction (shared with Dapper)
                using var efTransaction = await _context.Database.BeginTransactionAsync();

                var sqlTransaction = (SqlTransaction)efTransaction.GetDbTransaction();

                // Execute Stored Procedure via Dapper using EF’s connection + transaction
                var queryParameters = new DynamicParameters();
                queryParameters.Add("@LoggedUserId", _identityContext.UserId);
                queryParameters.Add("@TTDisposalItems", detailsTable.AsTableValuedParameter("TTDisposalItems"));
                queryParameters.Add("@RequestNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var result = await connection.QueryAsync<DisposalRequestResultDto>(
                    "SP_ManageDisposalRequest",
                    queryParameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: sqlTransaction
                );

                var resultSet = result.ToList();
                int status = queryParameters.Get<int>("@Status");
                string requestNumber = queryParameters.Get<string>("@RequestNumber");
                string message = queryParameters.Get<string>("@Message");

                if (status == 1)
                {
                    if (requests.Files is { Count: > 0 })
                    {
                        var fileSaveResponse = await SaveDisposalDocumentsAsync(requestNumber, requests.AppBaseUrl, requests.Files);

                        if (!fileSaveResponse.IsSucceeded)
                        {
                            await efTransaction.RollbackAsync();
                            return new Response<List<DisposalRequestResultDto>>(null, false, "Document upload failed.");
                        }
                    }
                    

                    await _context.SaveChangesAsync();
                    await efTransaction.CommitAsync();

                    await _emailNotifier.NotifyOnSubmissionAsync(requestNumber);
                }
                else
                {
                    await efTransaction.RollbackAsync();
                }

                return new Response<List<DisposalRequestResultDto>>(resultSet, status == 1, message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing ManageDisposalRequestAsync");
                return new Response<List<DisposalRequestResultDto>>(null, false, "Error processing request.");
            }
        }
        public async Task<Response<List<AssetDisposalDocumentDto>>> FetchDisposalDocumentsByRequestNumberAsync(string requestNumber)
        {
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var result = await connection.QueryAsync<AssetDisposalDocumentDto>(
                "SP_AssetDisposalGetRequestDocuments",
                new { RequestNumber = requestNumber },
                commandType: CommandType.StoredProcedure
            );

            var documents = result.ToList();

            return new Response<List<AssetDisposalDocumentDto>>(
                documents,
                documents.Any(),
                documents.Any() ? "Documents fetched successfully." : "No documents found."
            );
        }
        public async Task<Response<List<ViewAssetDisposalDetailsDto>>> FetchAssetDisposalForQuotationUploadAsync(DisposalRequestFilterDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@FromDate", filter.FromDate);
            queryParameters.Add("@ToDate", filter.ToDate);
            queryParameters.Add("@Status", filter.Status);
            queryParameters.Add("@SearchText", filter.SearchTxt);
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var result = await connection.QueryAsync<ViewAssetDisposalDetailsDto>(
                "SP_GetAssetDisposalForQuotationUpload",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            return new Response<List<ViewAssetDisposalDetailsDto>>([.. result], result.Any(), result.Any() ? "Data fetched successfully." : "No records found.");
        }
        public async Task<Response<List<AssetDisposalDocumentDto>>> FetchAssetDisposalQuotationDocumentsAsync(string requestNumber)
        {
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var result = await connection.QueryAsync<AssetDisposalDocumentDto>(
                "SP_GetAssetDisposalQuotationDocuments",
                new { RequestNumber = requestNumber },
                commandType: CommandType.StoredProcedure
            );

            var documents = result.ToList();

            return new Response<List<AssetDisposalDocumentDto>>(
                documents,
                documents.Any(),
                documents.Any() ? "Documents fetched successfully." : "No documents found."
            );
        }
        public async Task<Response<List<ViewAssetDisposalDetailsDto>>> FetchAssetsReadyForFinalDisposalAsync(DisposalRequestFilterDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@FromDate", filter.FromDate);
            queryParameters.Add("@ToDate", filter.ToDate);
            queryParameters.Add("@SearchText", filter.SearchTxt);
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var result = await connection.QueryAsync<ViewAssetDisposalDetailsDto>(
                "SP_GetAssetsReadyForFinalDisposal",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            return new Response<List<ViewAssetDisposalDetailsDto>>([.. result], result.Any(), result.Any() ? "Data fetched successfully." : "No records found.");
        }
        public async Task<Response<string>> SubmitDisposalQuotationAsync(DisposalDetailsRequestDto requests)
        {
            if (requests == null || !requests.MetaData.Any())
                return new Response<string>(null, false, "No disposal items provided.");

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));
            detailsTable.Columns.Add("AssetInventoryId", typeof(int));
            detailsTable.Columns.Add("Remarks", typeof(string));

            foreach (var detail in requests.MetaData)
                detailsTable.Rows.Add(detail.Id, detail.AssetInventoryId, detail.Remarks ?? string.Empty);

            // 🧩 Use EF’s connection
            var connection = (SqlConnection)_context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            // 🧩 Start EF transaction (shared with Dapper)
            using var efTransaction = await _context.Database.BeginTransactionAsync();

            var sqlTransaction = (SqlTransaction)efTransaction.GetDbTransaction();

            // Execute Stored Procedure via Dapper using EF’s connection + transaction
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@TTDisposalItems", detailsTable.AsTableValuedParameter("TTDisposalItems"));
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            var result = await connection.ExecuteAsync(
                        "SP_ManageDisposalQuotationRequest",
                        queryParameters,
                        commandType: CommandType.StoredProcedure,
                        transaction: sqlTransaction
                    );
            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");

            if (status == 1)
            {
                await SaveQuotationDocumentsAsync(requests.MetaData, requests.AppBaseUrl, requests.Files);

                await efTransaction.CommitAsync();
                await _emailNotifier.NotifyDisposalUploadQuatationAsync(requests.MetaData);

                return new Response<string>(null, true, message);
            }
            else
            {
                await efTransaction.RollbackAsync();
                return new Response<string>(null, false, message);
            }
        }
        public async Task<Response<string>> ProceedToDisposalAsync(DisposalDetailsRequestDto requests)
        {
            if (requests == null || !requests.MetaData.Any())
                return new Response<string>(null, false, "No disposal items provided.");
            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));
            detailsTable.Columns.Add("AssetInventoryId", typeof(int));
            detailsTable.Columns.Add("Remarks", typeof(string));

            foreach (var detail in requests.MetaData)
                detailsTable.Rows.Add(detail.Id, detail.AssetInventoryId, detail.Remarks ?? string.Empty);

            // 🧩 Use EF’s connection
            var connection = (SqlConnection)_context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            // 🧩 Start EF transaction (shared with Dapper)
            using var efTransaction = await _context.Database.BeginTransactionAsync();

            var sqlTransaction = (SqlTransaction)efTransaction.GetDbTransaction();

            // Execute Stored Procedure via Dapper using EF’s connection + transaction
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@TTDisposalItems", detailsTable.AsTableValuedParameter("TTDisposalItems"));
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            var result = await connection.ExecuteAsync(
                        "SP_FinalizeAssetDisposal",
                        queryParameters,
                        commandType: CommandType.StoredProcedure,
                        transaction: sqlTransaction
                    );
            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");

            if (status == 1)
            {
                await efTransaction.CommitAsync();


                //convert  
                // List<AssetDisposalItemMetaData>
                // List<DisposalItemsDataDto>


                // await _emailNotifier.NotifyFinalDisposalAsync(requests.MetaData);

                List<DisposalItemsDataDto> convertedData = requests.MetaData
                  .Select(x => new DisposalItemsDataDto
                  {
                      Id = x.Id,
                      AssetInventoryId = x.AssetInventoryId,
                      Remarks = x.Remarks
                  })
                  .ToList();


                await SaveFIAcknowledgementDocumentsAsync(requests.MetaData, requests.AppBaseUrl, requests.Files);
                await _emailNotifier.NotifyFinalDisposalAsync(convertedData);
                return new Response<string>(null, true, message);
            }
            else
            {
                await efTransaction.RollbackAsync();
                return new Response<string>(null, false, message);
            }
        }
        #endregion


        #region 🧭 For Logistics Admin
        public async Task<Response<List<ViewAssetDisposalDetailsDto>>> FetchDisposalApprovalListAsync(DisposalRequestFilterDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@FromDate", filter.FromDate);
            queryParameters.Add("@ToDate", filter.ToDate);
            queryParameters.Add("@Status", filter.Status);
            queryParameters.Add("@SearchText", filter.SearchTxt);
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var result = await connection.QueryAsync<ViewAssetDisposalDetailsDto>(
                "SP_AssetDisposalApproveOrRejectRequest",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            return new Response<List<ViewAssetDisposalDetailsDto>>([.. result], result.Any(), result.Any() ? "Data fetched successfully." : "No records found.");
        }
        public async Task<Response<List<ViewAssetDisposalDetailsDto>>> FetchAssetDisposalForOASCodeListAsync(DisposalRequestFilterDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@FromDate", filter.FromDate);
            queryParameters.Add("@ToDate", filter.ToDate);
            queryParameters.Add("@Status", filter.Status);
            queryParameters.Add("@SearchText", filter.SearchTxt);
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var result = await connection.QueryAsync<ViewAssetDisposalDetailsDto>(
                "SP_AssetDisposalForOASCode",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            return new Response<List<ViewAssetDisposalDetailsDto>>([.. result], result.Any(), result.Any() ? "Data fetched successfully." : "No records found.");
        }
        public async Task<Response<string>> ProcessDisposalApprovalAsync(ProcessDisposalApprovalDto requests)
        {
            if (requests == null || requests.Action == null || !requests.AssetDisposalItems.Any())
                return new Response<string>(null, false, "No disposal items provided.");

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));
            detailsTable.Columns.Add("AssetInventoryId", typeof(int));
            detailsTable.Columns.Add("Remarks", typeof(string));

            foreach (var detail in requests.AssetDisposalItems)
                detailsTable.Rows.Add(detail.Id, detail.AssetInventoryId, detail.Remarks ?? string.Empty);

            // 🧩 Use EF’s connection
            var connection = (SqlConnection)_context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            // 🧩 Start EF transaction (shared with Dapper)
            using var efTransaction = await _context.Database.BeginTransactionAsync();

            var sqlTransaction = (SqlTransaction)efTransaction.GetDbTransaction();

            // Execute Stored Procedure via Dapper using EF’s connection + transaction
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Action", requests.Action);
            queryParameters.Add("@TTDisposalItems", detailsTable.AsTableValuedParameter("TTDisposalItems"));
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            var result = await connection.ExecuteAsync(
                        "SP_ProcessDisposalApproval",
                        queryParameters,
                        commandType: CommandType.StoredProcedure,
                        transaction: sqlTransaction
                    );
            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");

            if (status == 1)
            {
                await _emailNotifier.NotifyDisposalApprovalAsync(requests.AssetDisposalItems, requests.Action);

                await efTransaction.CommitAsync();

                return new Response<string>(null, true, message);
            }
            else
            {
                await efTransaction.RollbackAsync();
                return new Response<string>(null, false, message);
            }

        }
        public async Task<Response<string>> UpdateDisposalOASCodeAsync(List<DisposalItemsDataDto> requests)
        {

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));
            detailsTable.Columns.Add("AssetInventoryId", typeof(int));
            detailsTable.Columns.Add("Remarks", typeof(string));

            foreach (var detail in requests)
                detailsTable.Rows.Add(detail.Id, detail.AssetInventoryId, detail.OASCode ?? string.Empty);

            // 🧩 Use EF’s connection
            var connection = (SqlConnection)_context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            // 🧩 Start EF transaction (shared with Dapper)
            using var efTransaction = await _context.Database.BeginTransactionAsync();

            var sqlTransaction = (SqlTransaction)efTransaction.GetDbTransaction();

            // Execute Stored Procedure via Dapper using EF’s connection + transaction
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@TTDisposalItems", detailsTable.AsTableValuedParameter("TTDisposalItems"));
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            var result = await connection.ExecuteAsync(
                        "SP_UpdateDisposalOASCode",
                        queryParameters,
                        commandType: CommandType.StoredProcedure,
                        transaction: sqlTransaction
                    );
            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");

            if (status == 1)
            {
                await efTransaction.CommitAsync();
                var metaDataList = requests
                .Select(x => new AssetDisposalItemMetaData
                {
                    Id = x.Id,
                    AssetInventoryId = x.AssetInventoryId,
                    Remarks = x.Remarks
                })
                .ToList();
                await _emailNotifier.NotifyOASUpdateAsync(metaDataList);

                return new Response<string>(null, true, message);
            }
            else
            {
                await efTransaction.RollbackAsync();
                return new Response<string>(null, false, message);
            }
        }
        #endregion



        public async Task<Response<string>> SaveDisposalAsync(DisposalRequestDto request)
        {

            var wwwRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            // ✅ Build separate upload folders
            var oasFolder = Path.Combine(wwwRootPath, "uploads", "disposals", "oas-files");
            var ackFolder = Path.Combine(wwwRootPath, "uploads", "disposals", "ack-files");

            // ✅ Ensure both directories exist
            Directory.CreateDirectory(oasFolder);
            Directory.CreateDirectory(ackFolder);

            // ✅ Save OAS file (if present)
            string oasFileUrl = null;
            if (request.OASFile != null && request.OASFile.Length > 0)
            {
                var oasFileName = $"{Guid.NewGuid()}_{Path.GetFileName(request.OASFile.FileName)}";
                var oasFilePath = Path.Combine(oasFolder, oasFileName);

                using (var oasStream = new FileStream(oasFilePath, FileMode.Create))
                    await request.OASFile.CopyToAsync(oasStream);

                // Build HTTP-accessible URL
                oasFileUrl = $"{request.AppBaseUrl}uploads/disposals/oas-files/{oasFileName}";
            }

            // ✅ Save Acknowledged file (if present)
            string ackFileUrl = null;
            if (request.AcknowledgedFile != null && request.AcknowledgedFile.Length > 0)
            {
                var ackFileName = $"{Guid.NewGuid()}_{Path.GetFileName(request.AcknowledgedFile.FileName)}";
                var ackFilePath = Path.Combine(ackFolder, ackFileName);

                using (var ackStream = new FileStream(ackFilePath, FileMode.Create))
                    await request.AcknowledgedFile.CopyToAsync(ackStream);

                ackFileUrl = $"{request.AppBaseUrl}uploads/disposals/ack-files/{ackFileName}";
            }



            return new Response<string>(null, 1 == 1, "No records found.");
        }








    }

}
