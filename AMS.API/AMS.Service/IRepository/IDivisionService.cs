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
    public interface IDivisionService
    {
        Task<Response<DivisionMasterDto>> CreateDivisionAsync(DivisionMasterDto state, string userId);
        Task<Response<List<DivisionDto>>> GetDivisionAsync();
        Task<Response<DivisionDto>> UpdateDivisionStatusAsync(int id, int userId);
        Task<Response<DivisionDto>> DeleteDivisionAsync(int id, int userId);

        Task<byte[]> ExcelExportAsync();
    }
}
