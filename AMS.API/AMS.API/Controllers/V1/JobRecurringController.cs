using AMS.Model.Dto.BackgroundJobs;
using AMS.RecurringScheduler.IRepository;
using Hangfire;
using Hangfire.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quartz;

namespace AMS.API.Controllers.V1
{
    [Route("api/v{version:apiVersion}/job-recurring")]
    [Authorize(AuthenticationSchemes = "Bearer", Policy = "RequireSystemAdminRole")]
    public class JobRecurringController(
        ISchedulerLicenseRecurring schedulerWorkerTimesheet,
        ILogger<JobRecurringController> logger) : BaseAPIV1Controller
    {
        private const string LicenseExpiryJobId = "license-expiry-alerts";
        private const string IndiaTimeZoneId = "India Standard Time";
        private const int ProcessingJobsPageSize = 100;

        private readonly ISchedulerLicenseRecurring _schedulerLicenseRecurring = schedulerWorkerTimesheet;
        private readonly ILogger<JobRecurringController> _logger = logger;

        [HttpGet("running-jobs")]
        public IActionResult GetRunningJobs()
        {
            var monitoringApi = JobStorage.Current.GetMonitoringApi();
            var processingJobs = monitoringApi.ProcessingJobs(0, ProcessingJobsPageSize);
            var recurringJobs = GetAllRecurringJobs();

            var result = new
            {
                Processing = processingJobs.Select(x => new
                {
                    JobId = x.Key,
                    Method = x.Value?.Job?.Method?.Name,
                    InProcessingState = x.Value?.InProcessingState,
                    ServerId = x.Value?.ServerId,
                    StartedAt = x.Value?.StartedAt
                }),
                Recurring = recurringJobs.Select(x => new
                {
                    x.Id,
                    x.Cron,
                    x.Queue,
                    x.LastExecution,
                    x.NextExecution,
                    x.Error,
                    x.LastJobState
                })
            };

            return Ok(result);
        }

        [HttpGet("job-status/{jobId}")]
        public IActionResult GetJobStatusById(string jobId)
        {
            if (string.IsNullOrWhiteSpace(jobId))
                return BadRequest("Job id is required.");

            var recurringJob = GetAllRecurringJobs().FirstOrDefault(x => x.Id == jobId);

            if (recurringJob is null)
                return NotFound(new { Message = "Recurring job not found.", JobId = jobId });

            return Ok(new
            {
                recurringJob.Id,
                recurringJob.Cron,
                recurringJob.Queue,
                recurringJob.LastExecution,
                recurringJob.NextExecution,
                recurringJob.LastJobId,
                recurringJob.LastJobState,
                recurringJob.Error,
                IsActive = string.IsNullOrWhiteSpace(recurringJob.Error)
            });
        }

        [HttpPost("stop-job/{jobId}")]
        public IActionResult StopRecurringJob(string jobId)
        {
            if (string.IsNullOrWhiteSpace(jobId))
                return BadRequest("Job id is required.");

            var exists = GetAllRecurringJobs().Any(x => x.Id == jobId);
            if (!exists)
                return NotFound(new { Message = "Recurring job not found.", JobId = jobId });

            RecurringJob.RemoveIfExists(jobId);
            _logger.LogInformation("Recurring job stopped: {JobId}", jobId);

            return Ok(new
            {
                Message = "Recurring job stopped successfully.",
                JobId = jobId
            });
        }

        [HttpPost("stop-all-jobs")]
        public IActionResult StopAllRecurringJobs()
        {
            var recurringJobs = GetAllRecurringJobs();

            foreach (var job in recurringJobs)
            {
                RecurringJob.RemoveIfExists(job.Id);
            }

            _logger.LogInformation("All recurring jobs stopped. Count: {Count}", recurringJobs.Count);

            return Ok(new
            {
                Message = "All recurring jobs stopped successfully.",
                Count = recurringJobs.Count
            });
        }

        [HttpPost("run-all-jobs")]
        public IActionResult RunAllRecurringJobs()
        {
            var recurringJobs = GetAllRecurringJobs();

            foreach (var job in recurringJobs)
            {
                RecurringJob.Trigger(job.Id);
            }

            _logger.LogInformation("All recurring jobs triggered. Count: {Count}", recurringJobs.Count);

            return Ok(new
            {
                Message = "All recurring jobs triggered successfully.",
                Count = recurringJobs.Count
            });
        }

        [HttpPost("generate-report")]
        public async Task<IActionResult> RunNow()
        {
            var count = await _schedulerLicenseRecurring.SendExpiryAlertsAsync("manual");
            return Ok(new { Sent = count });
        }

        [HttpPost("schedule-license-expiry-alerts")]
        public IActionResult ScheduleLicenseExpiryAlerts([FromBody] ScheduleJobRequest request)
        {
            if (!IsValidScheduleRequest(request))
                return BadRequest("Invalid cron expression parameters. Minutes, hours, and day are required.");

            try
            {
                var timeZone = TimeZoneInfo.FindSystemTimeZoneById(IndiaTimeZoneId);
                var cronExpression = BuildHangfireCronExpression(request);

                RecurringJob.AddOrUpdate(
                    LicenseExpiryJobId,
                    () => _schedulerLicenseRecurring.SendExpiryAlertsAsync("scheduled"),
                    cronExpression,
                    new RecurringJobOptions { TimeZone = timeZone });

                var nextExecution = GetNextExecution(request, timeZone);

                _logger.LogInformation("Recurring job scheduled. JobId: {JobId}, Cron: {Cron}", LicenseExpiryJobId, cronExpression);

                return Ok(new
                {
                    Message = "Job scheduled successfully!",
                    JobId = LicenseExpiryJobId,
                    CronExpression = cronExpression,
                    TimeZone = timeZone.DisplayName,
                    NextExecution = nextExecution
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to schedule recurring job: {JobId}", LicenseExpiryJobId);
                return BadRequest(new { Error = "Failed to schedule recurring job.", Details = ex.Message });
            }
        }

        private static bool IsValidScheduleRequest(ScheduleJobRequest request)
        {
            return request is not null
                   && !string.IsNullOrWhiteSpace(request.Minutes)
                   && !string.IsNullOrWhiteSpace(request.Hours)
                   && !string.IsNullOrWhiteSpace(request.DayOfWeek);
        }

        private static string BuildHangfireCronExpression(ScheduleJobRequest request)
        {
            return $"{request.Minutes} {request.Hours} {request.DayOfMonth ?? "*"} {request.Month ?? "*"} {request.DayOfWeek}";
        }

        private static DateTimeOffset? GetNextExecution(ScheduleJobRequest request, TimeZoneInfo timeZone)
        {
            var quartzDayOfMonth = request.DayOfMonth ?? "*";
            var quartzDayOfWeek = request.DayOfWeek ?? "*";

            if (quartzDayOfWeek != "*" && quartzDayOfWeek != "?")
                quartzDayOfMonth = "?";
            else
                quartzDayOfWeek = "?";

            var cron = new CronExpression($"0 {request.Minutes} {request.Hours} {quartzDayOfMonth} {request.Month ?? "*"} {quartzDayOfWeek}")
            {
                TimeZone = timeZone
            };

            return cron.GetNextValidTimeAfter(DateTimeOffset.Now);
        }

        private static List<RecurringJobDto> GetAllRecurringJobs()
        {
            return JobStorage.Current.GetConnection().GetRecurringJobs();
        }
    }
}
