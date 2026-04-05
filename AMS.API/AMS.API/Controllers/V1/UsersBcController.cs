using AMS.Service.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{
     
    public partial class UsersBcController : BaseAPIV1Controller
    {
        private readonly ILogger<UsersBcController> _logger;
        private readonly IUsersServiceBc _userService;
        public UsersBcController(IUsersServiceBc userService,ILogger<UsersBcController> logger)
        {
            _userService = userService;
            _logger = logger;
        }
        [HttpGet("search")]
        public async Task<IActionResult> GetUsersBySearchAsync([FromQuery] string query)
        {
            int userId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            return Ok(await _userService.GetUsersBySearchAsync(userId, query));
        }
    }
}
