using AMS.Model.Dto.Request.AssetVerification;
using AMS.Model.Dto.ViewDto.AssetVerification;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;

namespace AMS.Service.IRepository
{
    public interface IAssetVerificationService
    {
        Task<Response<VerificationCycleDto>> TriggerVerificationCycleAsync(TriggerVerificationCycleRequest request, CancellationToken cancellationToken = default);
        Task<PagedList<AssetVerificationAssetDto>> GetAssetsByUserAsync(AssetVerificationQueryParams queryParams, CancellationToken cancellationToken = default);
        Task<Response<VerificationActionResultDto>> SubmitAssetVerificationAsync(SubmitAssetVerificationRequest request, CancellationToken cancellationToken = default);
        Task<Response<VerificationActionResultDto>> ReviewVerificationAsync(ReviewVerificationRequest request, CancellationToken cancellationToken = default);
        Task<Response<VerificationActionResultDto>> FinalizeVerificationAsync(FinalizeVerificationRequest request, CancellationToken cancellationToken = default);
        Task<Response<AssetVerificationDashboardDto>> GetDashboardStatsAsync(int verificationCycleId, CancellationToken cancellationToken = default);
        Task<Response<int>> SendRemindersAsync(SendReminderRequest request, CancellationToken cancellationToken = default);
        Task<int> SendPendingRemindersJobAsync();
    }
}
