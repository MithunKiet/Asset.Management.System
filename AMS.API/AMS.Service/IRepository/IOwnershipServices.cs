using AMS.Model.Dto.ViewDto;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IOwnershipServices
    {
        Task<Response<List<OwnershipDto>>> GetOwnershipAsync();
    }
}
