using AMS.Model.Dto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request.PurchaseOrder;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.PurchaseOrderView;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IPurchaseOrderService
    {
        Task<Response<PurchaseOrderReqDto>> CreatePurchaseOrderAsync(PurchaseOrderReqDto purchaseOrderReqDto, string userId);

        Task<PagedList<ViewPurchaseOrderDto>> RetrievePaginatedPurchaseOrderAsync(PurchaseOrderParams purchaseOrderParams);

        Task<Response<List<PurchaseOrderTypeDto>>> GetOrderTypeAsync();

        Task<Response<PurchaseOrderReqDto>> GetPODetalsByIdAsync(int Id);

        Task<Response<PurchaseOrderReqDto>> DeletePurchaseOrderAsync(int id);

        Task<Response<string>> fatchPurchaseOrderCodeAsync(int orderId, string userId);

        Task<byte[]> ExcelExportAsync();

        Task<Response<string>> UploadOASDocsAsync(IFormFile file, int purchaseorderId, string rootPath, string baseUrl);
    }
}
