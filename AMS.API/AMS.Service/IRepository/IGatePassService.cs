using AMS.Model.Dto.GatePassDto;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.Request.PurchaseOrder;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.GatePassView;
using AMS.Model.Dto.ViewDto.PurchaseOrderView;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;


namespace AMS.Service.IRepository
{
    public interface IGatePassService
    {
        Task<Response<GatePassInventoryDto>> CreateGatePassAsync(GatePassInventoryDto gatePassInventoryDto, string userId);
        Task<PagedList<GatePassDetailsDto>> GetGatePassListByUserAsync(GatePassListParam gatepassParams, string userId);

        Task<Response<List<ViewAssetInventoryDto>>> FetchAssetApprovalListAsync(GatePassFilterDto filter);

        Task<Response<string>> ApproveGatePassAsync(ApproveGatePassRequest request, string userId);

        Task<GatePassPdfDto> GetGatePassPdfFromSP(string gatePassNumber);

        //Task<Response<PurchaseOrderReqDto>> DeleteGatePassAsync(int id);
    }
}
