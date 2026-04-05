using AMS.Model.Dto.Request.RaiseRequest;
using AMS.Model.Dto.ViewDto.RaiesRequest;
using AMS.Model.Entities.Views.RaiesRequest;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IRaiseRequestService
    {
        Task<Response<List<AssetAccessoriesRieseRequestDto>>> GetAssetAccessoriesForRieseRequestAsync();
        Task<Response<object>> RaiesRequestAsync(RaiesRequestDto requestDetails);
        Task<Response<string>> UpdateRequestByRoleAsync(RaiesRequestUpdateDto request);
        Task<Response<string>> UpdateRequestByRoleV2Async(List<RequestItemStatusUpdateDto> raiesRequest);
        Task<PagedList<RaiesRequestHeaderDto>> RetrievePaginatedRaiseRequestAsync(RaiesRequestHeaderParam @params);
        Task<Response<List<ViewRaiesRequestDetailDto>>> GetRaiesRequestDetailsByHeaderId(int raiesRequestHeaderId);
        Task<Response<List<RaiseRequestItemDto>>> GetRaiseRequestHeadersByRoleAsync(RaiseRequestHeaderQuery headerQuery);
        Task<Response<List<ViewRaiseRequestHeader>>> GetPendingRaiseRequestHeadersByRoleAsync();
        Task<PagedList<RaiesRequestHeaderDto>> GetUserRaiseRequestHeadersPagedAsync(RaiesRequestHeaderParam @params, string userId);
        Task<Response<object>> DeleteRaiesRequestAsync(int id);
                                                              
    }

}
