using AMS.Model.Dto;
using AMS.Model.Entities.IdentityTables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IMailNotifyService
    {
        Task<string> SendEmailAsync(MailRequestDto mailRequest);
        void SendEmailInBackground(MailRequestDto mailRequest);
    }
}
