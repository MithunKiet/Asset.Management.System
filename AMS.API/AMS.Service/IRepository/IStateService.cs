using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IStateService
    {
        Task<Response<StateMasterDto>> CreateStateAsync(StateMasterDto state, string userId);
        Task<Response<List<StateDto>>> GetStateAsync();
        Task<Response<List<StateDto>>> GetActiveStateAsync();
        Task<Response<StateDto>> UpdateStateStatusAsync(int id, int userId);
        Task<Response<StateDto>> DeleteStateAsync(int id, int userId);

        Task<byte[]> ExcelExportAsync();
    }
}
