using AMS.Model.Dto.AuthDto;
using AMS.Model.Entities.IdentityTables;
using AMS.Service.Helper;
using AMS.Service.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{
    public class AuthController(IAuthService auth, ILogger<AuthController> logger, UserManager<AppUser> userManager,
        OTPSecurityService otpService, IMemoryCache cache) : BaseAPIV1Controller
    {
        private readonly IAuthService _auth = auth;
        private readonly ILogger<AuthController> _logger = logger;
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly OTPSecurityService _otpService = otpService;
        private readonly IMemoryCache _cache = cache;

        #region AllowAnonymous
        [AllowAnonymous]
        [HttpGet("check-api-status")]
        public IActionResult Get()
        {
            var response = new { Message = "API Running Successfully.", IsSuccess = true };
            return Ok(response);
        }

        [AllowAnonymous] // This ensures no authorization is required
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            loginRequest.UserName = "systemadmin@yopmail.com";
            loginRequest.Password = "Haier,123";
            _logger.LogInformation("login Start");
            return Ok(await _auth.AuthenticateAsync(loginRequest));
        }


        

        [AllowAnonymous] // This ensures no authorization is required
        [HttpPost("admin-login")]
        public async Task<IActionResult> AdminLogin([FromBody] LoginRequestDto loginRequest)
        {
            loginRequest.UserName = "Viewer@yopmail.com";
            loginRequest.Password = "Haier,123";
            _logger.LogInformation("login Start");
            return Ok(await _auth.AuthenticateAsync(loginRequest));
        }
        [AllowAnonymous] // This ensures no authorization is required
        [HttpPost("end-user-login")]
        public async Task<IActionResult> EndUserLogin([FromBody] LoginRequestDto loginRequest)
        {
            loginRequest.UserName = "admin@yopmail.com";
            loginRequest.Password = "Haier,123";
            _logger.LogInformation("login Start");
            return Ok(await _auth.AuthenticateAsync(loginRequest));
        }


        [HttpGet("me")]
        public async Task<IActionResult> GetUserByTokenAsync()
        {
            return Ok(await _auth.MeAsync(User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("by-username")]
        public async Task<IActionResult> GetUserWithLatestPasswordByUsernameAsync(string userName)
        {
            return Ok(await _auth.GetUserWithLatestPasswordByUsernameAsync(userName));
        }

        [AllowAnonymous]
        [HttpPost("forgot-password/send-otp")]
        public async Task<IActionResult> SendResetlink([FromQuery] string email)
        {
            var origin = Request.Headers["origin"];
            var user = await _userManager.Users.Where(x => x.Email == email).FirstOrDefaultAsync();
            if (user == null)
            {
                return BadRequest($"Email does not exist");
            }
            return Ok(await _auth.SendOTPforForgetPassword(user.Id));
        }

        [AllowAnonymous]
        [HttpPost("reset-password-with-otp")]
        public async Task<IActionResult> GenratePasswordUsingOTP(GeneratePasswordDto genratePassword)
        {

            return Ok(await _auth.ResetPasswordAsync(genratePassword));
        }
        #endregion

        #region ChangePassword()
        [HttpPost("change-password")]
        [Authorize(AuthenticationSchemes = "Bearer")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto changePassword)
        {
            return Ok(await _auth.ChangePasswordAsync(Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value), changePassword));
        }
        #endregion


        #region ResetPasswordByAdminAsync()
        [HttpPost("admin/users/reset-password")]
        public async Task<IActionResult> ResetPasswordByAdminAsync(GeneratePasswordDto genratePassword)
        {
            return Ok(await _auth.ResetPasswordByAdminAsync(genratePassword));
        }
        #endregion

    }
}
