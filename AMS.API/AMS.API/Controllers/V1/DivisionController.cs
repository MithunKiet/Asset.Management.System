using AMS.Model.Dto.MasterDto;
using AMS.Service.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class DivisionController(IDivisionService division, ILogger<DivisionController> logger) : BaseAPIV1Controller
    {
        private readonly IDivisionService _division = division;
        private readonly ILogger<DivisionController> _logger = logger;


        [HttpPost("create-update")]
        public async Task<IActionResult> CreateDivisionAsync(DivisionMasterDto division)
        {
            return Ok(await _division.CreateDivisionAsync(division, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("Divisions")]
        public async Task<IActionResult> GetDivisionAsync()
        {
            return Ok(await _division.GetDivisionAsync());
        }

        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateDivisionStatusAsync([FromQuery] int id)
        {
            return Ok(await _division.UpdateDivisionStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteDivisionAsync([FromQuery] int id)
        {
            return Ok(await _division.DeleteDivisionAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _division.ExcelExportAsync();
            var fileName = $"DivisionMaster_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}
