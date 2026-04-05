using AMS.Service.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AMS.API.Controllers.V1
{
    
    public class OwnershipController(IOwnershipServices ownership, ILogger<TypeController> logger) : BaseAPIV1Controller
    {
        private readonly IOwnershipServices _ownership = ownership;
        private readonly ILogger<TypeController> _logger = logger;


        [HttpGet("ownerships")]
        public async Task<IActionResult> GetStateAsync()
        {
            return Ok(await _ownership.GetOwnershipAsync());
        }


    }
}
