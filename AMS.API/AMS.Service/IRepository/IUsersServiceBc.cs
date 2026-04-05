using AMS.Model.Dto;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IUsersServiceBc
    {
        Task<Response<List<SearchUserDto>>> GetUsersBySearchAsync(int userId, string searchText);
    }
}
