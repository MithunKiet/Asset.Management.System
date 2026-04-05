using AMS.RecurringScheduler.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.RecurringScheduler.IRepository
{
    public interface ISchedulerLicenseRecurring
    {
        void NotifySystemAdmin();
        Task<int> SendExpiryAlertsAsync(string triggeredBy = "system");
    }
}
