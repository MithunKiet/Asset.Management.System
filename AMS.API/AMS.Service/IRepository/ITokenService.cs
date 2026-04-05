using AMS.Model.Dto;
using AMS.Model.Dto.AuthDto;
using AMS.Model.Entities.IdentityTables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface ITokenService
    {
        Task<JwtTokenDto> CreateToken(AppUser user);
        Task<AuthDto> CreateTokenV1(AppUser user);
    }
}
