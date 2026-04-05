using AMS.Model.Dto.ViewDto.AssetVerification;
using AMS.Model.Entities.AssetVerification;
using AMS.Model.Helper;
using AMS.Model.Pagging;

namespace AMS.Service.IRepository
{
    public interface IAssetVerificationRepository
    {
        Task<bool> CycleExistsAsync(DateTime cycleMonth, CancellationToken cancellationToken = default);
        Task<VerificationCycle> CreateCycleAsync(VerificationCycle cycle, CancellationToken cancellationToken = default);
        Task<List<AssetVerificationRecord>> CreateCycleVerificationRecordsAsync(int cycleId, int createdByUserId, CancellationToken cancellationToken = default);
        Task<VerificationCycle> GetCycleByIdAsync(int cycleId, CancellationToken cancellationToken = default);
        Task<VerificationCycle> GetLatestOpenCycleAsync(CancellationToken cancellationToken = default);
        Task<PagedList<AssetVerificationAssetDto>> GetAssetsByUserAsync(AssetVerificationQueryParams queryParams, int userId, string role, CancellationToken cancellationToken = default);
        Task<int> SubmitAssetVerificationAsync(int cycleId, int bcmUserId, IEnumerable<AssetVerificationRecord> updates, CancellationToken cancellationToken = default);
        Task<int> ReviewVerificationAsync(int cycleId, int bmUserId, bool isApproved, string comments, IEnumerable<int> assetInventoryIds, CancellationToken cancellationToken = default);
        Task<int> FinalizeCycleAsync(int cycleId, int superAdminUserId, bool isApproved, string comments, CancellationToken cancellationToken = default);
        Task<AssetVerificationDashboardDto> GetDashboardStatsAsync(int cycleId, string role, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<VerificationUserDto>> GetVerificationUsersAsync(int organizationId, IEnumerable<string> roleNames, CancellationToken cancellationToken = default);
        Task<List<AssetVerificationRecord>> GetPendingReminderRecordsAsync(int? cycleId, CancellationToken cancellationToken = default);
        Task<List<(int UserId, string OfficialEmail, string FullName)>> GetUsersAsync(IEnumerable<int> userIds, CancellationToken cancellationToken = default);
        Task<int> SaveNotificationsAsync(IEnumerable<VerificationNotification> notifications, CancellationToken cancellationToken = default);
        Task<int> UpsertAssetConditionsFromFinalizedCycleAsync(int cycleId, int userId, CancellationToken cancellationToken = default);
        Task<int> AddApprovalLogAsync(ApprovalLog log, CancellationToken cancellationToken = default);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
