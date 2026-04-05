using AMS.Model.Dto.MasterDto;
using AMS.Service.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class StateController(IStateService state, ILogger<IStateService> logger) : BaseAPIV1Controller
    {
        private readonly IStateService _state = state;
        private readonly ILogger<IStateService> _logger = logger;
        
        [HttpPost("create-update")]
        public async Task<IActionResult> CreateStateAsync(StateMasterDto state)
        {
            return Ok(await _state.CreateStateAsync(state, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("states")]
        public async Task<IActionResult> GetStateAsync()
        {
            return Ok(await _state.GetStateAsync());
        }
        [HttpGet("active-states")]
        public async Task<IActionResult> GetActiveStateAsync()
        {
            return Ok(await _state.GetActiveStateAsync());
        }

        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateStateStatusAsync([FromQuery] int id)
        {
            return Ok(await _state.UpdateStateStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteStateAsync([FromQuery] int id)
        {
            return Ok(await _state.DeleteStateAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _state.ExcelExportAsync();
            var fileName = $"StateMaster_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

    }
}
