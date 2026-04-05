using AMS.Model.Dto.AuthDto;
using AMS.Model.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AMS.Model.Response;
using AMS.Model.Entities.IdentityTables;

namespace AMS.Service.IRepository
{
    public interface IAuthService
    {
        Task<Response<LoginResponseDto>> AuthenticateAsync(LoginRequestDto request);
        Task<Response<AuthResponseDto>> AuthenticateV1Async(LoginRequestDto request);
        Task<RefreshTokenDto> RefreshTokenAsync(string refreshToken);
        Task<Response<UserDto>> MeAsync(string userId);
        Task<Response<object>> GetUserWithLatestPasswordByUsernameAsync(string userName);
        Task<Response<string>> SendOTPforForgetPassword(int userId);
        Task<Response<object>> ResetPasswordAsync(GeneratePasswordDto model);
        Task<Response<string>> ChangePasswordAsync(int userId, ChangePasswordDto changePassword);
        Task<Response<object>> ResetPasswordByAdminAsync(GeneratePasswordDto model);
    }
}
