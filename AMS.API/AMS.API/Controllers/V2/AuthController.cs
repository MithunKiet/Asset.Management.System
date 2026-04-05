using AMS.Model.Dto.AuthDto;
using AMS.Model.Entities.IdentityTables;
using AMS.Service.IRepository;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AMS.API.Controllers.V2
{
    [AllowAnonymous]
    [ApiVersion("2.0")]
        public class AuthController(IAuthService authService, ILogger<AuthController> logger) : BaseAPIV2Controller
        {
            private readonly IAuthService _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            private readonly ILogger<AuthController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            /// <summary>
            /// Simple status check for the API.
            /// </summary>
            /// <returns>API running status message.</returns>
            [HttpGet("check-api-v2-status")]
            [AllowAnonymous]
            public IActionResult GetApiStatus()
            {
                _logger.LogInformation("API status check endpoint hit.");
                var response = new
                {
                    Message = "API Running Successfully.",
                    IsSuccess = true
                };
                return Ok(response);
            }

            /// <summary>
            /// Authenticates a user and returns JWT tokens.
            /// </summary>
            /// <param name="loginRequest">Login request DTO with user credentials.</param>
            /// <returns>Authentication result with tokens.</returns>
            [HttpPost("login")]
            [AllowAnonymous]
            public async Task<IActionResult> LoginAsync([FromBody] LoginRequestDto loginRequest)
            {
                _logger.LogInformation("Login started for user: {UserName}", loginRequest.UserName);
                var result = await _authService.AuthenticateV1Async(loginRequest);
                return Ok(result);
            }

            /// <summary>
            /// Issues a new access token using a valid refresh token.
            /// </summary>
            /// <param name="refreshRequest">Refresh request containing the refresh token.</param>
            /// <returns>New tokens if successful, 401 if invalid or expired.</returns>
            [HttpPost("refresh")]
            [AllowAnonymous]
            public async Task<IActionResult> RefreshAsync([FromBody] RefreshRequestDto refreshRequest)
            {
                _logger.LogInformation("Token refresh requested.");
                var result = await _authService.RefreshTokenAsync(refreshRequest.RefreshToken);

                if (result == null)
                {
                    _logger.LogWarning("Invalid or expired refresh token.");
                    return Unauthorized(new { message = "Invalid or expired refresh token." });
                }

                _logger.LogInformation("Token refresh successful.");
                return Ok(result);
            }
        }
     
    }

