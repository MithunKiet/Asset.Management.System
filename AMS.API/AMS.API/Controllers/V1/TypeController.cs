using AMS.Service.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AMS.API.Controllers.V1
{
     
    public class TypeController(ITypeService type, ILogger<TypeController> logger) : BaseAPIV1Controller
    {
        private readonly ITypeService _type = type;
        private readonly ILogger<TypeController> _logger = logger;
        
        [HttpGet("types")]
        public async Task<IActionResult> GetStateAsync()
        {
            return Ok(await _type.GetTypesAsync());
        }    
        
        // 
    }   
}
