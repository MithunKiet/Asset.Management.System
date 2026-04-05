using AMS.Model.Dto;
using AMS.Model.Dto.Asset;
using AMS.Model.Dto.Dashboard.Admin;
using AMS.Model.Dto.Dashboard.User;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Entities.Views.RaiesRequest;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IDashboardService
    {
        Task<Response<List<HODDashboardDto>>> GetHODAssetDashboard(int userId);
        Task<Response<List<AssetProcurementYearlySummaryDto>>> GetAssetProcurementYearlySummaryAsync(int financialYear);
        Task<Response<List<AssetProcurementSummaryDto>>> GetAssetProcurementSummaryAsync(AssetProcurementSummaryRequestDto requestDto);
        Task<Response<List<AdminDashboardDto>>> GetAdminDashboardSummaryAsync(AdminDashboardDto adminDashboardDto);
        Task<Response<UserDashboardDto>> GetUserDashboardSummary();
    }
}
