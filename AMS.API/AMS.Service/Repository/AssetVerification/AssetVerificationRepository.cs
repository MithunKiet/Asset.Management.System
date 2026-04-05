using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.ViewDto.AssetVerification;
using AMS.Model.Entities.Assets;
using AMS.Model.Entities.AssetVerification;
using AMS.Model.Enums;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AMS.Service.Repository.AssetVerification
{
    public class AssetVerificationRepository : IAssetVerificationRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IdentityContextDto _identityContext;
        public AssetVerificationRepository(ApplicationDbContext context, IdentityContextDto identityContext)
        {
            _context = context;
            _identityContext = identityContext;
        }

        public async Task<bool> CycleExistsAsync(DateTime cycleMonth, CancellationToken cancellationToken = default)
        {
            return await _context.VerificationCycles
                .AnyAsync(x => !x.IsDeleted && x.CycleMonth == cycleMonth.Date, cancellationToken);
        }

        public async Task<VerificationCycle> CreateCycleAsync(VerificationCycle cycle, CancellationToken cancellationToken = default)
        {
            await _context.VerificationCycles.AddAsync(cycle, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return cycle;
        }


        public async Task<List<AssetVerificationRecord>> CreateCycleVerificationRecordsAsync(int cycleId, int createdByUserId, CancellationToken cancellationToken = default)
        {
            var verificationUsers = (await GetVerificationUsersAsync(
                _identityContext.OrganizationId, ["SBU", "BM", "BCM"], cancellationToken)).ToList();

            var existingAssetIds = (await _context.AssetVerifications
                .Where(x => x.VerificationCycleId == cycleId && !x.IsDeleted)
                .Select(x => x.AssetInventoryId)
                .ToListAsync(cancellationToken))
                .ToHashSet();

            // Build all lookup dictionaries in-memory from the already-fetched verificationUsers (no extra DB trips)
            var bmUsersByBranchDept = BuildBmLookupByBranchDept(verificationUsers);
            var bmUsersByBranch = BuildBmLookupByBranch(verificationUsers);
            var bcmUsersByBranchLocationDept = BuildBcmLookupByBranchLocationDept(verificationUsers);
            var bcmUsersByBranchLocation = BuildBcmLookupByBranchLocation(verificationUsers);
            var now = DateTime.UtcNow;

            var assets = await _context.V_AssetInventoriesMaster
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDeleted && !existingAssetIds.Contains(x.Id) && x.OrganizationId == _identityContext.OrganizationId)
                .Select(x => new { x.Id, x.BranchId, x.LocationId, x.DepartmentId })
                .ToListAsync(cancellationToken);

            var records = assets
                .Select(x =>
                {
                    var bmUserId = ResolveBmUserId(x.BranchId.Value, x.DepartmentId, bmUsersByBranchDept, bmUsersByBranch);
                    var bcmUserId = ResolveBcmUserId(x.BranchId.Value, x.LocationId.Value, x.DepartmentId, bcmUsersByBranchLocationDept, bcmUsersByBranchLocation);
                    var sbuUserId = ResolveSbuUserId(verificationUsers, x.DepartmentId);

                    if (!bmUserId.HasValue || !bcmUserId.HasValue )
                    {
                        return null;
                    }
                    if (sbuUserId ==null)
                    {

                    }


                    return new AssetVerificationRecord
                    {
                        VerificationCycleId = cycleId,
                        AssetInventoryId = x.Id,
                        SBUUserId = sbuUserId,
                        BMUserId = bmUserId.Value,
                        BCMUserId = bcmUserId.Value,
                        VerificationStatus = AssetVerificationStatus.Pending,
                        DecisionStatus = AssetVerificationDecisionStatus.Pending,
                        UpdatedBy = createdByUserId,
                        UpdatedDate = now
                    };
                })
                .Where(x => x != null)
                .OrderBy(o => o.BCMUserId).ThenBy(o => o.BMUserId)
                .Cast<AssetVerificationRecord>()
                .ToList();

            if (records.Count > 0)
            {
                await _context.AssetVerifications.AddRangeAsync(records, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }

            return records;
        }

        public async Task<VerificationCycle> GetCycleByIdAsync(int cycleId, CancellationToken cancellationToken = default)
        {
            return await _context.VerificationCycles
                .FirstOrDefaultAsync(x => x.Id == cycleId && !x.IsDeleted, cancellationToken);
        }

        public async Task<VerificationCycle> GetLatestOpenCycleAsync(CancellationToken cancellationToken = default)
        {
            return await _context.VerificationCycles
                .Where(x => !x.IsDeleted && x.Status == AssetVerificationCycleStatus.Open)
                .OrderByDescending(x => x.CycleMonth)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<PagedList<AssetVerificationAssetDto>> GetAssetsByUserAsync(AssetVerificationQueryParams queryParams, int userId, string role, CancellationToken cancellationToken = default)
        {
            var userScope = await GetUserScopeAsync(userId, cancellationToken);
            if (userScope == null)
            {
                return await PagedList<AssetVerificationAssetDto>.FromResultAsync([], 0, queryParams.PageIndex, queryParams.PageSize);
            }

            var baseQuery =
                from verification in _context.AssetVerifications
                join cycle in _context.VerificationCycles on verification.VerificationCycleId equals cycle.Id
                join asset in _context.AssetInventories on verification.AssetInventoryId equals asset.Id
                join assetMaster in _context.AssetMasters on asset.AssetId equals assetMaster.Id
                join branch in _context.BranchMasters on asset.BranchId equals branch.Id into branchJoin
                from branch in branchJoin.DefaultIfEmpty()
                join location in _context.LocationMasters on asset.LocationId equals location.Id into locationJoin
                from location in locationJoin.DefaultIfEmpty()
                where !verification.IsDeleted
                      && !cycle.IsDeleted
                      && asset.IsActive
                      && !asset.IsDeleted
                      && (queryParams.VerificationCycleId == 0 || verification.VerificationCycleId == queryParams.VerificationCycleId)
                select new { verification, cycle, asset, assetMaster, branch, location };

            var normalizedRole = NormalizeRole(role);
            if (normalizedRole == "bcm")
            {
                if (!userScope.LocationId.HasValue)
                {
                    return await PagedList<AssetVerificationAssetDto>.FromResultAsync([], 0, queryParams.PageIndex, queryParams.PageSize);
                }

                baseQuery = baseQuery.Where(x => x.asset.BranchId == userScope.BranchId && x.asset.LocationId == userScope.LocationId.Value);
            }
            else if (normalizedRole == "bm")
            {
                baseQuery = baseQuery.Where(x => x.asset.BranchId == userScope.BranchId);
            }

            if (!string.IsNullOrWhiteSpace(queryParams.Status) && Enum.TryParse<AssetVerificationDecisionStatus>(queryParams.Status, true, out var decisionStatus))
            {
                baseQuery = baseQuery.Where(x => x.verification.DecisionStatus == decisionStatus);
            }

            if (!string.IsNullOrWhiteSpace(queryParams.SearchText))
            {
                var searchText = queryParams.SearchText.Trim().ToLower();
                baseQuery = baseQuery.Where(x =>
                    (x.asset.SAPCode ?? string.Empty).ToLower().Contains(searchText)
                    || (x.asset.SerialNumber ?? string.Empty).ToLower().Contains(searchText)
                    || (x.branch.Name ?? string.Empty).ToLower().Contains(searchText)
                    || (x.location.Name ?? string.Empty).ToLower().Contains(searchText));
            }

            var count = await baseQuery.CountAsync(cancellationToken);

            var pagedItems = await baseQuery
                .OrderBy(x => x.asset.SAPCode)
                .Skip((queryParams.PageIndex - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .Select(x => new AssetVerificationAssetDto
                {
                    AssetInventoryId = x.asset.Id,
                    VerificationCycleId = x.verification.VerificationCycleId,
                    DepartmentAssetCode = x.asset.DepartmentAssetCode,
                    AssetName = x.assetMaster.Name,
                    SerialNumber = x.asset.SerialNumber,
                    BranchName = x.branch != null ? x.branch.Name : string.Empty,
                    LocationName = x.location != null ? x.location.Name : string.Empty,
                    VerificationStatus = x.verification.VerificationStatus,
                    DecisionStatus = x.verification.DecisionStatus.ToString(),
                    Remarks = x.verification.Remarks,
                    DamageImagePath = x.verification.DamageImagePath,
                    BCMSubmittedAt = x.verification.BCMSubmittedAt,
                    BMActionAt = x.verification.BMActionAt
                })
                .ToListAsync(cancellationToken);

            return await PagedList<AssetVerificationAssetDto>.FromResultAsync(pagedItems, count, queryParams.PageIndex, queryParams.PageSize);
        }

        public async Task<int> SubmitAssetVerificationAsync(int cycleId, int bcmUserId, IEnumerable<AssetVerificationRecord> updates, CancellationToken cancellationToken = default)
        {
            var updateMap = updates.ToDictionary(x => x.AssetInventoryId, x => x);
            var userScope = await GetUserScopeAsync(bcmUserId, cancellationToken);
            if (userScope?.LocationId == null)
            {
                return 0;
            }

            var records = await (
                from verification in _context.AssetVerifications
                join asset in _context.AssetInventories on verification.AssetInventoryId equals asset.Id
                where verification.VerificationCycleId == cycleId
                      && !verification.IsDeleted
                      && asset.IsActive
                      && !asset.IsDeleted
                      && asset.BranchId == userScope.BranchId
                      && asset.LocationId == userScope.LocationId.Value
                      && updateMap.Keys.Contains(verification.AssetInventoryId)
                select verification)
                .ToListAsync(cancellationToken);

            foreach (var record in records)
            {
                var update = updateMap[record.AssetInventoryId];
                record.VerificationStatus = update.VerificationStatus;
                record.Remarks = update.Remarks;
                record.DamageImagePath = update.DamageImagePath;
                record.BCMSubmittedAt = DateTime.UtcNow;
                record.DecisionStatus = AssetVerificationDecisionStatus.Submitted;
                record.UpdatedBy = bcmUserId;
                record.UpdatedDate = DateTime.UtcNow;
            }

            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<int> ReviewVerificationAsync(int cycleId, int bmUserId, bool isApproved, string comments, IEnumerable<int> assetInventoryIds, CancellationToken cancellationToken = default)
        {
            var userScope = await GetUserScopeAsync(bmUserId, cancellationToken);
            if (userScope == null)
            {
                return 0;
            }

            var recordsQuery =
                from verification in _context.AssetVerifications
                join asset in _context.AssetInventories on verification.AssetInventoryId equals asset.Id
                where verification.VerificationCycleId == cycleId
                      && !verification.IsDeleted
                      && verification.DecisionStatus == AssetVerificationDecisionStatus.Submitted
                      && asset.IsActive
                      && !asset.IsDeleted
                      && asset.BranchId == userScope.BranchId
                select verification;

            if (assetInventoryIds != null && assetInventoryIds.Any())
            {
                recordsQuery = recordsQuery.Where(x => assetInventoryIds.Contains(x.AssetInventoryId));
            }

            var records = await recordsQuery.ToListAsync(cancellationToken);
            foreach (var record in records)
            {
                record.DecisionStatus = isApproved
                    ? AssetVerificationDecisionStatus.Approved
                    : AssetVerificationDecisionStatus.Rejected;
                record.BMActionAt = DateTime.UtcNow;
                record.BMComments = comments;
                record.UpdatedBy = bmUserId;
                record.UpdatedDate = DateTime.UtcNow;
            }

            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<int> FinalizeCycleAsync(int cycleId, int superAdminUserId, bool isApproved, string comments, CancellationToken cancellationToken = default)
        {
            var cycle = await _context.VerificationCycles
                .FirstOrDefaultAsync(x => x.Id == cycleId && !x.IsDeleted, cancellationToken);

            if (cycle == null)
            {
                return 0;
            }

            var records = await _context.AssetVerifications
                .Where(x => x.VerificationCycleId == cycleId && !x.IsDeleted)
                .ToListAsync(cancellationToken);

            foreach (var record in records)
            {
                record.DecisionStatus = isApproved
                    ? AssetVerificationDecisionStatus.FinalApproved
                    : AssetVerificationDecisionStatus.FinalRejected;
                record.FinalActionAt = DateTime.UtcNow;
                record.FinalComments = comments;
                record.UpdatedBy = superAdminUserId;
                record.UpdatedDate = DateTime.UtcNow;
            }

            cycle.Status = isApproved ? AssetVerificationCycleStatus.Finalized : AssetVerificationCycleStatus.Closed;
            cycle.FinalizedByUserId = superAdminUserId;
            cycle.FinalizedAt = DateTime.UtcNow;
            cycle.UpdatedBy = superAdminUserId;
            cycle.UpdatedDate = DateTime.UtcNow;

            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<AssetVerificationDashboardDto> GetDashboardStatsAsync(int cycleId, string role, int userId, CancellationToken cancellationToken = default)
        {
            var userScope = await GetUserScopeAsync(userId, cancellationToken);
            if (userScope == null)
            {
                return new AssetVerificationDashboardDto
                {
                    VerificationCycleId = cycleId,
                    Role = role
                };
            }

            var query =
                from verification in _context.AssetVerifications
                join asset in _context.AssetInventories on verification.AssetInventoryId equals asset.Id
                where verification.VerificationCycleId == cycleId
                      && !verification.IsDeleted
                      && asset.IsActive
                      && !asset.IsDeleted
                select new { verification, asset };

            var normalizedRole = NormalizeRole(role);
            if (normalizedRole == "bcm")
            {
                if (!userScope.LocationId.HasValue)
                {
                    return new AssetVerificationDashboardDto
                    {
                        VerificationCycleId = cycleId,
                        Role = role
                    };
                }

                query = query.Where(x => x.asset.BranchId == userScope.BranchId && x.asset.LocationId == userScope.LocationId.Value);
            }
            else if (normalizedRole == "bm")
            {
                query = query.Where(x => x.asset.BranchId == userScope.BranchId);
            }

            return new AssetVerificationDashboardDto
            {
                VerificationCycleId = cycleId,
                Role = role,
                TotalAssets = await query.CountAsync(cancellationToken),
                PendingCount = await query.CountAsync(x => x.verification.DecisionStatus == AssetVerificationDecisionStatus.Pending, cancellationToken),
                SubmittedCount = await query.CountAsync(x => x.verification.DecisionStatus == AssetVerificationDecisionStatus.Submitted, cancellationToken),
                ApprovedCount = await query.CountAsync(x => x.verification.DecisionStatus == AssetVerificationDecisionStatus.Approved, cancellationToken),
                RejectedCount = await query.CountAsync(x => x.verification.DecisionStatus == AssetVerificationDecisionStatus.Rejected, cancellationToken),
                FinalApprovedCount = await query.CountAsync(x => x.verification.DecisionStatus == AssetVerificationDecisionStatus.FinalApproved, cancellationToken),
                FinalRejectedCount = await query.CountAsync(x => x.verification.DecisionStatus == AssetVerificationDecisionStatus.FinalRejected, cancellationToken)
            };
        }

        public async Task<IEnumerable<VerificationUserDto>> GetVerificationUsersAsync(int organizationId, IEnumerable<string> roleNames, CancellationToken cancellationToken = default)
        {
            var normalizedRoles = (roleNames ?? Enumerable.Empty<string>())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (normalizedRoles.Length == 0)
            {
                return Enumerable.Empty<VerificationUserDto>();
            }

            var connectionString = _context.Database.GetConnectionString();
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Database connection string is not configured.");
            }

            await using var connection = new SqlConnection(connectionString);
            var command = new CommandDefinition(
                VerificationQueries.GetVerificationUsers,
                new
                {
                    OrganizationId = organizationId,
                    RoleNames = normalizedRoles
                },
                cancellationToken: cancellationToken);

            var users = await connection.QueryAsync<VerificationUserDto>(command);
            return users;
        }

        public async Task<List<AssetVerificationRecord>> GetPendingReminderRecordsAsync(int? cycleId, CancellationToken cancellationToken = default)
        {
            var cycleQuery = _context.VerificationCycles
                .Where(x => !x.IsDeleted && x.Status == AssetVerificationCycleStatus.Open && x.DueDate >= DateTime.UtcNow.Date);

            if (cycleId.HasValue)
            {
                cycleQuery = cycleQuery.Where(x => x.Id == cycleId.Value);
            }

            var eligibleCycleIds = await cycleQuery.Select(x => x.Id).ToListAsync(cancellationToken);
            if (eligibleCycleIds.Count == 0)
            {
                return new List<AssetVerificationRecord>();
            }

            return await _context.AssetVerifications
                .Where(x => eligibleCycleIds.Contains(x.VerificationCycleId)
                            && !x.IsDeleted
                            && x.DecisionStatus != AssetVerificationDecisionStatus.FinalApproved)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<(int UserId, string OfficialEmail, string FullName)>> GetUsersAsync(IEnumerable<int> userIds, CancellationToken cancellationToken = default)
        {
            var normalizedIds = userIds.Distinct().ToList();
            if (normalizedIds.Count == 0)
            {
                return new List<(int UserId, string OfficialEmail, string FullName)>();
            }

            var users = await _context.Users
                .Where(x => normalizedIds.Contains(x.Id) && !x.IsDeleted && x.IsActive)
                .Select(x => new { x.Id, x.OfficialEmail, x.FirstName, x.LastName })
                .ToListAsync(cancellationToken);

            return users
                .Select(x => (x.Id, x.OfficialEmail ?? string.Empty, $"{x.FirstName} {x.LastName}".Trim()))
                .ToList();
        }

        public async Task<int> SaveNotificationsAsync(IEnumerable<VerificationNotification> notifications, CancellationToken cancellationToken = default)
        {
            await _context.VerificationNotifications.AddRangeAsync(notifications, cancellationToken);
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<int> UpsertAssetConditionsFromFinalizedCycleAsync(int cycleId, int userId, CancellationToken cancellationToken = default)
        {
            var records = await _context.AssetVerifications
                .Where(x => x.VerificationCycleId == cycleId
                            && !x.IsDeleted
                            && x.DecisionStatus == AssetVerificationDecisionStatus.FinalApproved)
                .ToListAsync(cancellationToken);

            if (records.Count == 0)
            {
                return 0;
            }

            var conditionMasterLookup = await _context.ConditionMasters
                .Where(x => !x.IsDeleted)
                .ToDictionaryAsync(x => x.Name.ToLower(), x => x.Id, cancellationToken);

            var inventories = await _context.AssetInventories
                .Where(x => records.Select(r => r.AssetInventoryId).Contains(x.Id) && !x.IsDeleted)
                .ToListAsync(cancellationToken);

            foreach (var inventory in inventories)
            {
                var verification = records.First(x => x.AssetInventoryId == inventory.Id);
                var conditionName = MapConditionName(verification.VerificationStatus).ToLower();
                if (conditionMasterLookup.TryGetValue(conditionName, out var conditionId))
                {
                    inventory.ConditionId = conditionId;
                    inventory.UpdatedBy = userId;
                    inventory.UpdatedDate = DateTime.UtcNow;
                }
            }

            return await _context.SaveChangesAsync(cancellationToken);
        }

        private static string MapConditionName(AssetVerificationStatus status)
        {
            return status switch
            {
                AssetVerificationStatus.Available => "Available",
                AssetVerificationStatus.Working => "Working",
                AssetVerificationStatus.Damaged => "Damaged",
                AssetVerificationStatus.NotWorking => "Not Working",
                AssetVerificationStatus.Stolen => "Stolen",
                _ => "Available"
            };
        }

        public async Task<int> AddApprovalLogAsync(ApprovalLog log, CancellationToken cancellationToken = default)
        {
            await _context.ApprovalLogs.AddAsync(log, cancellationToken);
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }

        private async Task<UserScopeDto> GetUserScopeAsync(int userId, CancellationToken cancellationToken)
        {
            return await _context.V_AspNetUsers
                .AsNoTracking()
                .Where(x => x.Id == userId && x.IsActive && !x.IsDeleted && x.BranchId.HasValue)
                .Select(x => new UserScopeDto
                {
                    BranchId = x.BranchId.Value,
                    LocationId = x.LocationId
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        private static Dictionary<int, int> BuildBmLookupByBranch(IReadOnlyList<VerificationUserDto> users)
        {
            return users
                .Where(x => string.Equals(x.Role, "BM", StringComparison.OrdinalIgnoreCase) && x.BranchId.HasValue)
                .GroupBy(x => x.BranchId!.Value)
                .ToDictionary(g => g.Key, g => g.First().UserId);
        }

        private static Dictionary<(int BranchId, int DepartmentId), int> BuildBmLookupByBranchDept(IReadOnlyList<VerificationUserDto> users)
        {
            return users
                .Where(x => string.Equals(x.Role, "BM", StringComparison.OrdinalIgnoreCase) && x.BranchId.HasValue && x.DepartmentId.HasValue)
                .GroupBy(x => (x.BranchId!.Value, x.DepartmentId!.Value))
                .ToDictionary(g => g.Key, g => g.First().UserId);
        }

        private static Dictionary<(int BranchId, int LocationId), int> BuildBcmLookupByBranchLocation(IReadOnlyList<VerificationUserDto> users)
        {
            return users
                .Where(x => string.Equals(x.Role, "BCM", StringComparison.OrdinalIgnoreCase) && x.BranchId.HasValue && x.LocationId.HasValue)
                .GroupBy(x => (x.BranchId!.Value, x.LocationId!.Value))
                .ToDictionary(g => g.Key, g => g.First().UserId);
        }

        private static Dictionary<(int BranchId, int LocationId, int DepartmentId), int> BuildBcmLookupByBranchLocationDept(IReadOnlyList<VerificationUserDto> users)
        {
            return users
                .Where(x => string.Equals(x.Role, "BCM", StringComparison.OrdinalIgnoreCase) && x.BranchId.HasValue && x.LocationId.HasValue && x.DepartmentId.HasValue)
                .GroupBy(x => (x.BranchId!.Value, x.LocationId!.Value, x.DepartmentId!.Value))
                .ToDictionary(g => g.Key, g => g.First().UserId);
        }

        private static int? ResolveBmUserId(int branchId, int? departmentId,
            Dictionary<(int BranchId, int DepartmentId), int> bmUsersByBranchDept,
            Dictionary<int, int> bmUsersByBranch)
        {
            if (departmentId.HasValue && bmUsersByBranchDept.TryGetValue((branchId, departmentId.Value), out var bmByDept))
            {
                return bmByDept;
            }

            if (bmUsersByBranch.TryGetValue(branchId, out var bmByBranch))
            {
                return bmByBranch;
            }

            return null;
        }

        private static int? ResolveBcmUserId(
            int branchId,
            int locationId,
            int? departmentId,
            Dictionary<(int BranchId, int LocationId, int DepartmentId), int> bcmUsersByBranchLocationDept,
            Dictionary<(int BranchId, int LocationId), int> bcmUsersByBranchLocation)
        {
            if (departmentId.HasValue && bcmUsersByBranchLocationDept.TryGetValue((branchId, locationId, departmentId.Value), out var bcmByDept))
            {
                return bcmByDept;
            }

            if (bcmUsersByBranchLocation.TryGetValue((branchId, locationId), out var bcmByLocation))
            {
                return bcmByLocation;
            }

            return null;
        }

        private static int? ResolveSbuUserId(
            IEnumerable<VerificationUserDto> verificationUsers,
            int? departmentId)
        {
            if (verificationUsers == null)
            {
                return null;
            }

            foreach (var user in verificationUsers)
            {
                if (user.DepartmentId == departmentId &&
                    string.Equals(user.Role, "SBU", StringComparison.OrdinalIgnoreCase))
                {
                    return user.UserId;
                }
            }

            return null;
        }

        private static string NormalizeRole(string role)
        {
            return (role ?? string.Empty).Trim().ToLowerInvariant();
        }

        private sealed class UserScopeDto
        {
            public int BranchId { get; set; }
            public int? LocationId { get; set; }
        }
    }
}
