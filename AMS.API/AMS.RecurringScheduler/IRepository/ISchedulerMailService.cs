using AMS.Model.Dto;

namespace AMS.RecurringScheduler.IRepository
{
    public interface ISchedulerMailService
    {
        Task<string> SendEmailAsync(MailRequest mailRequest);
        void SendEmailInBackground(MailRequest mailRequest);
    }
}
