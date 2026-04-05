using AMS.Model.Dto;
using AMS.Model.Dto.Request.AssetVerification;
using AMS.Model.Dto.ViewDto.AssetVerification;
using AMS.Model.Entities.AssetVerification;
using AMS.Model.Enums;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Model.Settings;
using AMS.Service.IRepository;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AMS.Service.Repository.AssetVerification
{
    public class AssetVerificationService(IAssetVerificationRepository repository, IMailNotifyService mailNotifyService, IdentityContextDto identityContext, ILogger<AssetVerificationService> logger, IOptions<AssetVerificationSettings> settings) : IAssetVerificationService
    {
        private readonly IAssetVerificationRepository _repository = repository;
        private readonly IMailNotifyService _mailNotifyService = mailNotifyService;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly ILogger<AssetVerificationService> _logger = logger;
        private readonly AssetVerificationSettings _settings = settings.Value;

        public async Task<Response<VerificationCycleDto>> TriggerVerificationCycleAsync(TriggerVerificationCycleRequest request, CancellationToken cancellationToken = default)
        {
            EnsureRole("superadmin", "admin");

            if (string.IsNullOrWhiteSpace(request.CycleMonth) || !DateTime.TryParse($"{request.CycleMonth}-01", out var cycleMonth))
            {
                return Response<VerificationCycleDto>.Fail("Invalid CycleMonth format. Use yyyy-MM.");
            }

            cycleMonth = new DateTime(cycleMonth.Year, cycleMonth.Month, 1);
            if (await _repository.CycleExistsAsync(cycleMonth, cancellationToken))
            {
                return Response<VerificationCycleDto>.Fail("Verification cycle already exists for the requested month.");
            }

            var openDate = request.OpenDate?.Date ?? new DateTime(cycleMonth.Year, cycleMonth.Month, _settings.OpenDayOfMonth).AddMonths(1);
            var windowDays = request.VerificationWindowDays.GetValueOrDefault(_settings.VerificationWindowDays);
            var dueDate = openDate.AddDays(windowDays - 1);
            var cycleCode = $"AV-{cycleMonth:yyyyMM}";

            var cycle = new VerificationCycle
            {
                CycleCode = cycleCode,
                CycleMonth = cycleMonth,
                OpenDate = openDate,
                DueDate = dueDate,
                VerificationWindowDays = windowDays,
                Status = AssetVerificationCycleStatus.Open,
                TriggeredByUserId = _identityContext.UserId,
                CreatedBy = _identityContext.UserId,
                Remarks = request.Remarks
            };

            var created = await _repository.CreateCycleAsync(cycle, cancellationToken);




            var generatedRecords = await _repository.CreateCycleVerificationRecordsAsync(created.Id, _identityContext.UserId, cancellationToken);

            await _repository.AddApprovalLogAsync(new ApprovalLog
            {
                VerificationCycleId = created.Id,
                ActionByUserId = _identityContext.UserId,
                ActionByRole = ResolvePrimaryRole(),
                ActionStatus = AssetVerificationDecisionStatus.Pending,
                Comments = $"Cycle triggered with {generatedRecords.Count} asset records."
            }, cancellationToken);

            //await SendCycleTriggeredNotificationsAsync(created, cancellationToken);

            return Response<VerificationCycleDto>.Success(new VerificationCycleDto
            {
                Id = created.Id,
                CycleCode = created.CycleCode,
                CycleMonth = created.CycleMonth,
                OpenDate = created.OpenDate,
                DueDate = created.DueDate,
                Status = created.Status,
                Remarks = created.Remarks
            }, "Verification cycle triggered successfully.");
        }

        public async Task<PagedList<AssetVerificationAssetDto>> GetAssetsByUserAsync(AssetVerificationQueryParams queryParams, CancellationToken cancellationToken = default)
        {
            var role = ResolvePrimaryRole();

            if (queryParams.VerificationCycleId == 0)
            {
                var latestCycle = await _repository.GetLatestOpenCycleAsync(cancellationToken);
                if (latestCycle != null)
                {
                    queryParams.VerificationCycleId = latestCycle.Id;
                }
            }

            return await _repository.GetAssetsByUserAsync(queryParams, _identityContext.UserId, role, cancellationToken);
        }

        public async Task<Response<VerificationActionResultDto>> SubmitAssetVerificationAsync(SubmitAssetVerificationRequest request, CancellationToken cancellationToken = default)
        {
            EnsureRole("bcm");

            if (request.Items == null || request.Items.Count == 0)
            {
                return Response<VerificationActionResultDto>.Fail("At least one asset verification item is required.");
            }

            var cycle = await _repository.GetCycleByIdAsync(request.VerificationCycleId, cancellationToken);
            if (cycle == null || cycle.Status != AssetVerificationCycleStatus.Open)
            {
                return Response<VerificationActionResultDto>.Fail("Cycle is not open for submission.");
            }

            var updates = request.Items.Select(x => new AssetVerificationRecord
            {
                AssetInventoryId = x.AssetInventoryId,
                VerificationStatus = x.VerificationStatus,
                Remarks = x.Remarks,
                DamageImagePath = x.DamageImagePath
            });

            var affected = await _repository.SubmitAssetVerificationAsync(request.VerificationCycleId, _identityContext.UserId, updates, cancellationToken);

            await _repository.AddApprovalLogAsync(new ApprovalLog
            {
                VerificationCycleId = request.VerificationCycleId,
                ActionByUserId = _identityContext.UserId,
                ActionByRole = "BCM",
                ActionStatus = AssetVerificationDecisionStatus.Submitted,
                Comments = $"Submitted {request.Items.Count} records."
            }, cancellationToken);

            return Response<VerificationActionResultDto>.Success(new VerificationActionResultDto
            {
                VerificationCycleId = request.VerificationCycleId,
                AffectedCount = affected,
                Message = "Verification submitted successfully."
            });
        }

        public async Task<Response<VerificationActionResultDto>> ReviewVerificationAsync(ReviewVerificationRequest request, CancellationToken cancellationToken = default)
        {
            EnsureRole("bm");

            var cycle = await _repository.GetCycleByIdAsync(request.VerificationCycleId, cancellationToken);
            if (cycle == null || cycle.Status != AssetVerificationCycleStatus.Open)
            {
                return Response<VerificationActionResultDto>.Fail("Cycle is not open for review.");
            }

            var affected = await _repository.ReviewVerificationAsync(
                request.VerificationCycleId,
                _identityContext.UserId,
                request.IsApproved,
                request.Comments,
                request.AssetInventoryIds,
                cancellationToken);

            await _repository.AddApprovalLogAsync(new ApprovalLog
            {
                VerificationCycleId = request.VerificationCycleId,
                ActionByUserId = _identityContext.UserId,
                ActionByRole = "BM",
                ActionStatus = request.IsApproved ? AssetVerificationDecisionStatus.Approved : AssetVerificationDecisionStatus.Rejected,
                Comments = request.Comments
            }, cancellationToken);

            return Response<VerificationActionResultDto>.Success(new VerificationActionResultDto
            {
                VerificationCycleId = request.VerificationCycleId,
                AffectedCount = affected,
                Message = request.IsApproved ? "Verification approved by BM." : "Verification rejected by BM."
            });
        }

        public async Task<Response<VerificationActionResultDto>> FinalizeVerificationAsync(FinalizeVerificationRequest request, CancellationToken cancellationToken = default)
        {
            EnsureRole("superadmin", "admin");

            var cycle = await _repository.GetCycleByIdAsync(request.VerificationCycleId, cancellationToken);
            if (cycle == null)
            {
                return Response<VerificationActionResultDto>.Fail("Verification cycle not found.");
            }

            var affected = await _repository.FinalizeCycleAsync(
                request.VerificationCycleId,
                _identityContext.UserId,
                request.IsApproved,
                request.Comments,
                cancellationToken);

            if (request.IsApproved)
            {
                await _repository.UpsertAssetConditionsFromFinalizedCycleAsync(request.VerificationCycleId, _identityContext.UserId, cancellationToken);
            }

            await _repository.AddApprovalLogAsync(new ApprovalLog
            {
                VerificationCycleId = request.VerificationCycleId,
                ActionByUserId = _identityContext.UserId,
                ActionByRole = ResolvePrimaryRole(),
                ActionStatus = request.IsApproved ? AssetVerificationDecisionStatus.FinalApproved : AssetVerificationDecisionStatus.FinalRejected,
                Comments = request.Comments
            }, cancellationToken);

            return Response<VerificationActionResultDto>.Success(new VerificationActionResultDto
            {
                VerificationCycleId = request.VerificationCycleId,
                AffectedCount = affected,
                Message = request.IsApproved ? "Final approval completed and inventory updated." : "Final rejection completed."
            });
        }

        public async Task<Response<AssetVerificationDashboardDto>> GetDashboardStatsAsync(int verificationCycleId, CancellationToken cancellationToken = default)
        {
            var cycleId = verificationCycleId;
            if (cycleId == 0)
            {
                var latestCycle = await _repository.GetLatestOpenCycleAsync(cancellationToken);
                if (latestCycle == null)
                {
                    return Response<AssetVerificationDashboardDto>.Fail("No active verification cycle found.");
                }

                cycleId = latestCycle.Id;
            }

            var role = ResolvePrimaryRole();
            var stats = await _repository.GetDashboardStatsAsync(cycleId, role, _identityContext.UserId, cancellationToken);
            stats.VerificationCycleId = cycleId;

            return Response<AssetVerificationDashboardDto>.Success(stats);
        }

        public async Task<Response<int>> SendRemindersAsync(SendReminderRequest request, CancellationToken cancellationToken = default)
        {
            EnsureRole("superadmin", "admin", "systemadministrator");
            var sentCount = await SendReminderInternalAsync(request.VerificationCycleId, cancellationToken);
            return Response<int>.Success(sentCount, "Reminder dispatch completed.");
        }

        public async Task<int> SendPendingRemindersJobAsync()
        {
            try
            {
                return await SendReminderInternalAsync(null, CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Asset verification reminder background job failed.");
                return 0;
            }
        }

        private async Task<int> SendReminderInternalAsync(int? verificationCycleId, CancellationToken cancellationToken)
        {
            var records = await _repository.GetPendingReminderRecordsAsync(verificationCycleId, cancellationToken);
            if (records.Count == 0)
            {
                return 0;
            }

            var groupedByBcm = records
                .GroupBy(x => new { x.VerificationCycleId, x.BCMUserId })
                .ToList();

            var recipientIds = groupedByBcm.Select(x => x.Key.BCMUserId).Distinct().ToList();
            var users = await _repository.GetUsersAsync(recipientIds, cancellationToken);
            var userLookup = users.ToDictionary(x => x.UserId, x => x);

            var notifications = new List<VerificationNotification>();

            foreach (var group in groupedByBcm)
            {
                if (!userLookup.TryGetValue(group.Key.BCMUserId, out var recipient))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(recipient.OfficialEmail))
                {
                    continue;
                }

                var subject = $"Asset Verification Reminder | Cycle #{group.Key.VerificationCycleId}";
                var body = BuildReminderBody(recipient.FullName, group.Key.VerificationCycleId, group.Count());

                await _mailNotifyService.SendEmailAsync(new MailRequestDto
                {
                    ToEmail = recipient.OfficialEmail,
                    Subject = subject,
                    BodyHtml = body
                });

                notifications.Add(new VerificationNotification
                {
                    VerificationCycleId = group.Key.VerificationCycleId,
                    RecipientUserId = recipient.UserId,
                    NotificationType = AssetVerificationNotificationType.Reminder,
                    Subject = subject,
                    Body = body,
                    IsSent = true,
                    SentAt = DateTime.UtcNow
                });
            }

            if (notifications.Count > 0)
            {
                await _repository.SaveNotificationsAsync(notifications, cancellationToken);
            }

            return notifications.Count;
        }

        private async Task SendCycleTriggeredNotificationsAsync(VerificationCycle cycle, CancellationToken cancellationToken)
        {
            var records = await _repository.GetPendingReminderRecordsAsync(cycle.Id, cancellationToken);
            var userIds = records.SelectMany(x => new[] { x.BCMUserId, x.BMUserId }).Distinct().ToList();
            var recipients = await _repository.GetUsersAsync(userIds, cancellationToken);

            string cycleNotificationTemplate = string.Empty;
            try
            {
                using var reader = new StreamReader("./EmailTemplates/AssetVerificationCycleNotification.html");
                cycleNotificationTemplate = await reader.ReadToEndAsync();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to load AssetVerificationCycleNotification template. Falling back to inline email body.");
            }

            var notifications = new List<VerificationNotification>();
            foreach (var recipient in recipients)
            {
                if (string.IsNullOrWhiteSpace(recipient.OfficialEmail))
                {
                    continue;
                }

                var subject = $"Asset Verification Cycle Started | {cycle.CycleCode}";
                var body = BuildCycleStartBody(recipient.FullName, cycle, cycleNotificationTemplate);

                await _mailNotifyService.SendEmailAsync(new MailRequestDto
                {
                    ToEmail = recipient.OfficialEmail,
                    Subject = subject,
                    BodyHtml = body
                });

                notifications.Add(new VerificationNotification
                {
                    VerificationCycleId = cycle.Id,
                    RecipientUserId = recipient.UserId,
                    NotificationType = AssetVerificationNotificationType.CycleTriggered,
                    Subject = subject,
                    Body = body,
                    IsSent = true,
                    SentAt = DateTime.UtcNow
                });
            }

            if (notifications.Count > 0)
            {
                await _repository.SaveNotificationsAsync(notifications, cancellationToken);
            }
        }

        private string BuildCycleStartBody(string fullName, VerificationCycle cycle, string template)
        {
            if (string.IsNullOrWhiteSpace(template))
            {
                return BuildCycleStartBody(fullName, cycle);
            }

            return template
                .Replace("{{FullName}}", fullName)
                .Replace("{{CycleCode}}", cycle.CycleCode)
                .Replace("{{OpenDate}}", cycle.OpenDate.ToString("dd-MMM-yyyy"))
                .Replace("{{DueDate}}", cycle.DueDate.ToString("dd-MMM-yyyy"))
                .Replace("{{VerificationWindowDays}}", cycle.VerificationWindowDays.ToString())
                .Replace("{{PortalUrl}}", "#");
        }

        private string BuildCycleStartBody(string fullName, VerificationCycle cycle)
        {
            return $@"
                <div style='font-family:Segoe UI,Arial,sans-serif;background:#f8fafc;padding:20px;'>
                    <div style='max-width:700px;margin:0 auto;background:#ffffff;border:1px solid #e2e8f0;border-radius:10px;padding:24px;'>
                        <h2 style='margin:0 0 10px;color:#0f172a;'>Asset Verification Window Open</h2>
                        <p style='margin:0 0 12px;'>Dear {fullName},</p>
                        <p style='margin:0 0 12px;'>Cycle <strong>{cycle.CycleCode}</strong> is now open for verification.</p>
                        <table style='width:100%;border-collapse:collapse;'>
                            <tr><td style='padding:8px;border:1px solid #e2e8f0;'>Open Date</td><td style='padding:8px;border:1px solid #e2e8f0;'>{cycle.OpenDate:dd-MMM-yyyy}</td></tr>
                            <tr><td style='padding:8px;border:1px solid #e2e8f0;'>Due Date</td><td style='padding:8px;border:1px solid #e2e8f0;'>{cycle.DueDate:dd-MMM-yyyy}</td></tr>
                            <tr><td style='padding:8px;border:1px solid #e2e8f0;'>Window</td><td style='padding:8px;border:1px solid #e2e8f0;'>{cycle.VerificationWindowDays} days</td></tr>
                        </table>
                        <p style='margin-top:12px;'>Please complete the action in AMS portal before deadline.</p>
                    </div>
                </div>";
        }

        private string BuildReminderBody(string fullName, int cycleId, int pendingCount)
        {
            return $@"
                <div style='font-family:Segoe UI,Arial,sans-serif;background:#fffaf0;padding:20px;'>
                    <div style='max-width:700px;margin:0 auto;background:#ffffff;border:1px solid #fed7aa;border-radius:10px;padding:24px;'>
                        <h2 style='margin:0 0 10px;color:#9a3412;'>Asset Verification Reminder</h2>
                        <p style='margin:0 0 8px;'>Dear {fullName},</p>
                        <p style='margin:0 0 8px;'>You still have <strong>{pendingCount}</strong> pending asset verification items in cycle <strong>{cycleId}</strong>.</p>
                        <p style='margin:0;'>Please submit before verification window closes.</p>
                    </div>
                </div>";
        }

        private void EnsureRole(params string[] allowedRoles)
        {
            var userRoles = _identityContext.Roles.Select(x => x.ToLowerInvariant()).ToHashSet();
            if (!allowedRoles.Any(role => userRoles.Contains(role.ToLowerInvariant())))
            {
                throw new UnauthorizedAccessException("You are not authorized to perform this action.");
            }
        }

        private string ResolvePrimaryRole()
        {
            var roles = _identityContext.Roles.Select(x => x.ToLowerInvariant()).ToList();
            if (roles.Contains("superadmin")) return "SuperAdmin";
            if (roles.Contains("admin")) return "Admin";
            if (roles.Contains("bm")) return "BM";
            if (roles.Contains("bcm")) return "BCM";
            if (roles.Contains("systemadministrator")) return "SystemAdministrator";
            return roles.FirstOrDefault() ?? "Unknown";
        }
    }
}
