using AMS.RecurringScheduler.IRepository;

namespace AMS.API.Extensions
{
    public class SchedulerExtensions : IHostedService
    {
        private readonly ILogger<SchedulerExtensions> _logger;
        private readonly ISchedulerLicenseRecurring _worker;

        public SchedulerExtensions(ILogger<SchedulerExtensions> logger, ISchedulerLicenseRecurring worker)
        {
            _logger = logger;
            _worker = worker;
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("service has been  started at :- " + DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK"));
           // Task.Factory.StartNew(() => _worker.SendExpiryAlertsAsync("hangfire"), cancellationToken);
            //Task.Factory.StartNew(() => _worker.SchedulerTwo(cancellationToken), cancellationToken);
            //return _worker.SchedulerTaskforEDI(cancellationToken);
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Service has stopped at :-" + DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK"));
            return Task.CompletedTask;
        }
    }
}
