using AMS.Model.Dto.ViewDto;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IAppSettingService
    {
        Task<bool> GetSettingValueAsync(string key, string organizationId, string departmentId);
        bool GetSettingValue(string key, string organizationId, string departmentId);
        Task<Response<List<AppSettingDto>>> GetDepartmentSettingValue(string key, int organizationId, int departmentId);

        Task<bool> GetDownTimeValue(string key, int organizationId, int departmentId);
    }
}
