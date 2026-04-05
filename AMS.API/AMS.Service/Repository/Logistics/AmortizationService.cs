using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Entities.Logistics.Amortization;
using AMS.Model.Entities.Logistics.Disposal;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AMS.Service.Notifications.Logistics;
using Dapper;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository.Logistics
{
    public class AmortizationService(IConfiguration config, IdentityContextDto identityContext, AmortizationNotifier emailNotifier,
        ApplicationDbContext context) : IAmortizationService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IConfiguration _config = config;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly AmortizationNotifier _emailNotifier = emailNotifier;

        #region Private Method
        private async Task<List<AssetAmortizationRequestDetailView>> FetchFilteredAmortizationRequestDetailsAsync(AmortizationDetailsRequestFilterDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@FromDate", filter.FromDate);
            queryParameters.Add("@ToDate", filter.ToDate);
            queryParameters.Add("@Status", filter.Status);
            queryParameters.Add("@SearchTxt", filter.SearchTxt);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            // Dapper returns IEnumerable -> MUST convert to List
            var result = (await connection.QueryAsync<AssetAmortizationRequestDetailView>(
                "SP_GetAmortizationFilteredList",
                queryParameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            // Attach related data
            await AttachQuotationDocumentsAsync(result);
            await AttachPurchaseOrderDocumentsAsync(result);
            await AttachAmortizationInstallmentsAsync(result);

            return result;
        }

        private async Task AttachQuotationDocumentsAsync(List<AssetAmortizationRequestDetailView> items)
        {
            if (items == null || items.Count == 0)
                return;

            var detailIds = items.Select(x => x.Id).ToList();

            var allDocs = await _context.AssetAmortizationQuotationDocuments
                .Where(x => detailIds.Contains(x.DetailId) && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

            var groupedDocs = allDocs
                .GroupBy(x => x.DetailId)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var item in items)
            {
                if (groupedDocs.TryGetValue(item.Id, out var docs))
                {
                    item.AmortizationQuotationDocuments = docs;  // Direct assign — no need AddRange
                }
                else
                {
                    item.AmortizationQuotationDocuments = [];
                }
            }
        }

        private async Task AttachPurchaseOrderDocumentsAsync(List<AssetAmortizationRequestDetailView> items)
        {
            if (items == null || items.Count == 0)
                return;

            var detailIds = items.Select(x => x.Id).ToList();

            var allDocs = await _context.AssetAmortizationPurchaseOrderDocuments
                .Where(x => detailIds.Contains(x.DetailId) && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

            var groupedDocs = allDocs
                .GroupBy(x => x.DetailId)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var item in items)
            {
                if (groupedDocs.TryGetValue(item.Id, out var docs))
                {
                    item.AmortizationPurchaseOrderDocuments = docs;  // Direct assign — no need AddRange
                }
                else
                {
                    item.AmortizationPurchaseOrderDocuments = [];
                }
            }
        }

        private async Task AttachAmortizationInstallmentsAsync(List<AssetAmortizationRequestDetailView> items)
        {
            if (items == null || items.Count == 0)
                return;

            var detailIds = items.Select(x => x.Id).ToList();

            var allInstallments = await _context.AssetAmortizationInstallments
                .Where(x => detailIds.Contains(x.DetailId) && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

            var groupedDocs = allInstallments
                .GroupBy(x => x.DetailId)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var item in items)
            {
                if (groupedDocs.TryGetValue(item.Id, out var docs))
                {
                    item.AssetAmortizationInstallments = docs;  // Direct assign — no need AddRange
                }
                else
                {
                    item.AssetAmortizationInstallments = [];
                }
            }
        }

        private async Task<Response<bool>> SavePurchaseOrderDocumentsAsync(List<AmortizationDetailsWithOAS> amortizationItems, string appBaseUrl, IFormFileCollection files)
        {
            if (amortizationItems == null || !amortizationItems.Any())
                return new Response<bool>(false, false, "No disposal items provided.");

            if (files == null || files.Count == 0)
                return new Response<bool>(false, false, "No files uploaded.");

            // 🔹 Base folder: /wwwroot/uploads/disposal/quotation
            var uploadRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "amortization", "purchase-order");
            if (!Directory.Exists(uploadRoot))
                Directory.CreateDirectory(uploadRoot);

            var documentsToAdd = new List<AssetAmortizationPurchaseOrderDocument>();

            var disposalDetailIds = amortizationItems
                .Select(o => (long)o.DetailId).Distinct().ToList();

            foreach (var detailId in disposalDetailIds)
            {
                if (detailId == null)
                    return new Response<bool>(false, false, $"Invalid disposal item ID: {detailId}");

                // Optional subfolder for each header
                var headerFolder = Path.Combine(uploadRoot, $"Detail_{detailId}");
                if (!Directory.Exists(headerFolder))
                    Directory.CreateDirectory(headerFolder);

                foreach (var file in files)
                {
                    var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var physicalPath = Path.Combine(headerFolder, uniqueFileName);
                    var relativePath = $"/uploads/amortization/purchase-order/Detail_{detailId}/{uniqueFileName}";

                    await using var stream = new FileStream(physicalPath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    var document = new AssetAmortizationPurchaseOrderDocument
                    {
                        DetailId = detailId,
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

            await _context.AssetAmortizationPurchaseOrderDocuments.AddRangeAsync(documentsToAdd);
            await _context.SaveChangesAsync();

            return new Response<bool>(true, true, "Quotation documents uploaded successfully.");
        }
        #endregion

        #region Public Method
        public async Task<Response<List<AmortizationExistingResultDto>>> CreateRequestAsync(AmortizationRequestDto requests)
        {
            var detailsTable = new DataTable();
            detailsTable.Columns.Add("AssetId", typeof(int));
            detailsTable.Columns.Add("Quantity", typeof(int));

            foreach (var detail in requests.AssetItems)
            {
                detailsTable.Rows.Add(detail.AssetId, detail.Quantity);
            }
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@TTAmortizationAssets", detailsTable.AsTableValuedParameter("TTAmortizationAssets"));
            queryParameters.Add("@Remarks", requests.Remarks);
            queryParameters.Add("@RequestNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var result = await connection.QueryAsync<AmortizationExistingResultDto>(
                   "SP_ManageAmortizationRequest",
                   queryParameters,
                   commandType: CommandType.StoredProcedure
                   ).ConfigureAwait(false);

            var duplicateSerialNo = result.ToList();
            int status = queryParameters.Get<int>("@Status");
            string requestNumber = queryParameters.Get<string>("@RequestNumber");
            string message = queryParameters.Get<string>("@Message");
            if (status == 1)
            {
                await _emailNotifier.NotifyOnSubmissionAsync(requestNumber);
            }
            return new Response<List<AmortizationExistingResultDto>>(duplicateSerialNo, status == 1, message: message);
        }

        public async Task<Response<List<AssetAmortizationRequestDetailView>>> GetApprovedAmortizationDetailsAsync(AmortizationDetailsRequestFilterDto filter)
        {
            filter.Status = "Approved";
            var result = await FetchFilteredAmortizationRequestDetailsAsync(filter);
            return new Response<List<AssetAmortizationRequestDetailView>>([.. result], result.Count != 0, result.Count != 0 ? "Data fetched successfully." : "No records found.");
        }

        public async Task<Response<List<AssetAmortizationRequestDetailView>>> GetFilteredAmortizationRequestDetailsAsync(AmortizationDetailsRequestFilterDto filter)
        {
            var result = await FetchFilteredAmortizationRequestDetailsAsync(filter);
            if (result.Count == 0)
                return new Response<List<AssetAmortizationRequestDetailView>>([], false, "No records found.");
            await AttachQuotationDocumentsAsync(result);
            return new Response<List<AssetAmortizationRequestDetailView>>(result, true, "Data fetched successfully.");
        }

        public async Task<Response<List<AssetAmortizationRequestDetailView>>> GetAmortizedAndDirectPurchaseAssetsAsync(AmortizationDetailsRequestFilterDto filter)
        {
            filter.Status = null;
            List<string> status = ["Approved", "POUploded"];
            var result = await FetchFilteredAmortizationRequestDetailsAsync(filter);
            result = [.. result.Where(x => status.Contains(x.Status))];
            result = [.. result.Where(x => x.IsAmortized == filter.IsAmortized)];
            if (result.Count == 0)
                return new Response<List<AssetAmortizationRequestDetailView>>([], false, "No records found.");
            return new Response<List<AssetAmortizationRequestDetailView>>(result, true, "Data fetched successfully.");
        }

        public async Task<Response<List<AssetAmortizationRequestDetailView>>> GetAssetsWithUploadedQuotationsAsync(AmortizationDetailsRequestFilterDto filter)
        {
            filter.Status = null;
            List<string> status = ["Approved", "POUploded"];

            var result = await FetchFilteredAmortizationRequestDetailsAsync(filter);
            result = [.. result.Where(x => status.Contains(x.Status))];
            result = [.. result.Where(x => x.HasQuotationDocuments == true && (filter.IsAmortized == null || x.IsAmortized == filter.IsAmortized))];
            if (result.Count == 0)
                return new Response<List<AssetAmortizationRequestDetailView>>([], false, "No records found.");

            return new Response<List<AssetAmortizationRequestDetailView>>(result, true, "Data fetched successfully.");
        }

        public async Task<Response<bool>> UploadAmortizationDocumentAsync(IFormFileCollection files, int amortizationDetailId, string rootPath, string baseUrl)
        {
            if (files == null || files.Count == 0)
                return new Response<bool>(false, false, "No files uploaded.");

            // Base folder
            var uploadRoot = Path.Combine(rootPath, "wwwroot", "uploads", "amortization", "quotation");
            if (!Directory.Exists(uploadRoot))
                Directory.CreateDirectory(uploadRoot);

            // Get HeaderId
            var headerId = await _context.V_AssetAmortizationRequestDetails
                .Where(x => x.Id == amortizationDetailId)
                .Select(o => o.HeaderId)
                .FirstOrDefaultAsync();

            if (headerId == 0)
                return new Response<bool>(false, false, "Invalid amortization detail id.");

            var headerFolder = Path.Combine(uploadRoot, $"Header_{headerId}");
            if (!Directory.Exists(headerFolder))
                Directory.CreateDirectory(headerFolder);

            var documentsToAdd = new List<AssetAmortizationQuotationDocument>();

            foreach (var formFile in files)   // 👈 Correct way (IFormCollection.Files)
            {
                if (formFile.Length <= 0) continue;

                var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(formFile.FileName)}";
                var physicalPath = Path.Combine(headerFolder, uniqueName);

                // Save file
                await using (var stream = new FileStream(physicalPath, FileMode.Create))
                {
                    await formFile.CopyToAsync(stream);
                }

                // Relative URL for DB
                var relativePath = $"uploads/amortization/quotation/Header_{headerId}/{uniqueName}";

                var document = new AssetAmortizationQuotationDocument
                {
                    DetailId = amortizationDetailId,
                    DocumentType = Path.GetExtension(formFile.FileName),
                    FileName = formFile.FileName,
                    BaseApiUrl = baseUrl,
                    FilePath = relativePath,
                    CreatedBy = _identityContext.UserId,
                    CreatedDate = DateTime.Now,
                    IsActive = true,
                    IsDeleted = false
                };

                documentsToAdd.Add(document);
            }

            await _context.AssetAmortizationQuotationDocuments.AddRangeAsync(documentsToAdd);
            await _context.SaveChangesAsync();

            return new Response<bool>(true, true, "Quotation documents uploaded successfully.");
        }

        public async Task<Response<string>> SubmitAmortizationPurchaseOrderAsync(AmortizationDetailsRequestDto requests)
        {
            if (requests == null || requests.MetaData.Count == 0)
                return new Response<string>(null, false, "No disposal items provided.");

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("DetailId", typeof(int));
            detailsTable.Columns.Add("OASCode", typeof(string));
            detailsTable.Columns.Add("VendorId", typeof(int));
            detailsTable.Columns.Add("Amount", typeof(decimal));
            detailsTable.Columns.Add("Installment", typeof(int));

            foreach (var detail in requests.MetaData)
                detailsTable.Rows.Add(detail.DetailId, detail.OASCode, detail.VendorId, detail.Amount, detail.Installment);

            // 🧩 Use EF’s connection
            var connection = (SqlConnection)_context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            // 🧩 Start EF transaction (shared with Dapper)
            using var efTransaction = await _context.Database.BeginTransactionAsync();

            var sqlTransaction = (SqlTransaction)efTransaction.GetDbTransaction();

            // Execute Stored Procedure via Dapper using EF’s connection + transaction
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@TTAmortizationDetailsWithOAS", detailsTable.AsTableValuedParameter("TTAmortizationDetailsWithOAS"));
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            var result = await connection.ExecuteAsync(
                        "SP_ProcessAmortizationPurchaseOrder",
                        queryParameters,
                        commandType: CommandType.StoredProcedure,
                        transaction: sqlTransaction
                    );
            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");

            if (status == 1)
            {



                await SavePurchaseOrderDocumentsAsync(requests.MetaData, requests.AppBaseUrl, requests.Files);

                await efTransaction.CommitAsync();
                //await _emailNotifier.NotifyDisposalUploadQuatationAsync(requests.MetaData);

                return new Response<string>(null, true, message);
            }
            else
            {
                await efTransaction.RollbackAsync();
                return new Response<string>(null, false, message);
            }
        }

        public async Task<Response<bool>> DeleteAmortizationQuatationDocumentsAsync(long detailId)
        {
            var documents = await _context.AssetAmortizationQuotationDocuments
                .Where(x => x.DetailId == detailId && !x.IsDeleted)
                .ToListAsync();

            if (documents == null || documents.Count == 0)
                return new Response<bool>(false, false, "Document not found.");

            foreach (var doc in documents)
            {
                //var cleanPath = doc.FilePath
                //    .Replace("\\", "/")
                //    .Trim()
                //    .TrimStart('/')
                //    .Replace("wwwroot/", "");

                //var physicalPath = Path.Combine(
                //    Directory.GetCurrentDirectory(),
                //    "wwwroot",
                //    cleanPath
                //);

                //physicalPath = Path.GetFullPath(physicalPath);

                //if (System.IO.File.Exists(physicalPath))
                //    System.IO.File.Delete(physicalPath);

                // Soft delete
                doc.IsDeleted = true;
                doc.DeletedBy = _identityContext.UserId;
                doc.DeletedDate = DateTime.Now;

                _context.AssetAmortizationQuotationDocuments.Update(doc);
            }

            await _context.SaveChangesAsync();

            return new Response<bool>(true, true, "Document deleted successfully.");
        }

        public async Task<Response<string>> ApproveAmortizationAsync(List<AmortizationApprovalDto> approvalDtos)
        {
            if (approvalDtos == null || approvalDtos.Count == 0)
                return new Response<string>(null, false, "No transfer items selected.");

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("AssetId", typeof(int));
            detailsTable.Columns.Add("IsAmortization", typeof(bool));
            detailsTable.Columns.Add("ApproverRemarks", typeof(string));

            foreach (var item in approvalDtos)
                detailsTable.Rows.Add(item.DetailId, item.IsAmortization, item.ApproverRemarks ?? string.Empty);

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@AmortizationDetails", detailsTable.AsTableValuedParameter("TTAmortizationDetails"));
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var rowsAffected = await connection.ExecuteAsync(
                "SP_ApproveAmortizationDetails",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            string message = queryParameters.Get<string>("@Message");
            int status = queryParameters.Get<int>("@Status");

            if (status == 1)
            {
                var ids = approvalDtos.Select(x => x.DetailId).ToList();
                await _emailNotifier.NotifyAssetAmortizationAfterApprovedAsync(ids);
            }
            // ✅ Return final response
            return new Response<string>(
                data: null,
                succeeded: status == 1,
                message: message
            );
        }

        public async Task<Response<string>> RejectAmortizationAsync(List<int> ids)
        {
            if (ids == null || ids.Count == 0)
                return new Response<string>(null, false, "No transfer items selected.");

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));

            foreach (var id in ids)
                detailsTable.Rows.Add(id);

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@AmortizationDetailIds", detailsTable.AsTableValuedParameter("TTTransferDetailIds"));
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var rowsAffected = await connection.ExecuteAsync(
                "SP_RejectAmortizationDetails",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            string message = queryParameters.Get<string>("@Message");
            int status = queryParameters.Get<int>("@Status");

            if (status == 1)
            {
                await _emailNotifier.NotifyAssetAmortizationRejectedAsync(ids);
            }
            // ✅ Return final response
            return new Response<string>(
                data: null,
                succeeded: status == 1,
                message: message
            );
        }

        public async Task<Response<string>> ManageAssetAmortizationInstallmentAsync(AmortizationInstallmentRequestDto request)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@DetailId", request.DetailId);
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@InstallmentDate", request.InstallmentDate);
            queryParameters.Add("@PaidAmount", request.PaidAmount);
            queryParameters.Add("@Remarks", request.Remarks);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var rowsAffected = await connection.ExecuteAsync(
                "SP_ManageAssetAmortizationInstallment",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            string message = queryParameters.Get<string>("@Message");
            int status = queryParameters.Get<int>("@Status");

            //if (status == 1)
            //{
            //    await _emailNotifier.NotifyAssetAmortizationRejectedAsync(ids);
            //}
            // ✅ Return final response
            return new Response<string>(
                data: null,
                succeeded: status == 1,
                message: message
            );
        }




        public async Task<Response<List<AssetAmortizationRequestDetailView>>> GetAmortizationDetailsAsync(long detailId)
        {
            var result = await _context.V_AssetAmortizationRequestDetails.Where(o => o.Id == detailId && !o.IsDeleted)
            .ToListAsync();

            bool hasData = result.Count > 0;
            await AttachQuotationDocumentsAsync(result);
            await AttachPurchaseOrderDocumentsAsync(result);
            await AttachAmortizationInstallmentsAsync(result);

            return new Response<List<AssetAmortizationRequestDetailView>>(
                data: result,
                succeeded: hasData,
                message: hasData ? "Data fetched successfully." : "No records found."
            );
        }


         



        #endregion
    }
}

