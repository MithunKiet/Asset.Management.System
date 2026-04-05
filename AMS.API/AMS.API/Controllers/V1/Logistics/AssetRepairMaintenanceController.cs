using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Dto.MasterDto;
using AMS.Service.IRepository;
using AMS.Service.IRepository.Logistics;
using AMS.Service.Repository.Logistics;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1.Logistics
{
    [Route("api/v{version:apiVersion}/logistics/assets/repair-maintenance")]
    public class AssetRepairMaintenanceController(IAssetRepairMaintenanceService repairMaintenance) : BaseAPIV1Controller
    {

        // POST /
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] List<RepairMaintenanceRequestDto> requests)
            => Ok(await repairMaintenance.SubmitRepairRequestsAsync(requests));

        // GET /?fromDate=...&toDate=...&searchTxt=...
        [HttpGet]
        public async Task<IActionResult> GetFilteredAsync([FromQuery] AssetRepairMaintenanceRequestFilterDto filter)
            => Ok(await repairMaintenance.GetRepairMaintenanceRequestsAsync(filter));

        // GET /{requestNumber}
        [HttpGet("{requestNumber}")]
        public async Task<IActionResult> GetByNumberAsync(string requestNumber)
            => Ok(await repairMaintenance.GetRepaireRequestByRequestNumberAsync(requestNumber));

        // GET /items?status=Pending
        [HttpGet("items")]
        public async Task<IActionResult> GetFilteredItemsAsync([FromQuery] AssetRepairMaintenanceRequestFilterDto filter)
            => Ok(await repairMaintenance.GetFilteredRepairMaintenanceItemsAsync(filter));

        // GET /{requestNumber}/items
        [HttpGet("{requestNumber}/items")]
        public async Task<IActionResult> GetItemsByRequestNumberAsync(string requestNumber)
            => Ok(await repairMaintenance.GetItemsByRequestNumberAsync(requestNumber));

        // PATCH /{requestNumber}/status
        [HttpPatch("status")]
        public async Task<IActionResult> UpdateStatusAsync([FromBody] UpdateRepairStatusDto dto)
            => Ok(await repairMaintenance.UpdateRequestStatusAsync(dto));

        // PATCH /items/{itemId}/inspection-date
        [HttpPatch("item/inspection-date")]
        public async Task<IActionResult> UpdateInspectionDateAsync( [FromBody] UpdateRepairStatusDto dto)
            => Ok(await repairMaintenance.UpdateInspectionDateAsync(dto));

        // PATCH /items/{itemId}/non-repairable
        [HttpPatch("item/non-repairable")]
        public async Task<IActionResult> MarkAsNonRepairableAsync([FromBody] UpdateRepairStatusDto dto)
            => Ok(await repairMaintenance.UpdateNonRepairableAsync(dto));

        // GET: /requests/export
        [HttpGet("details/export")]
        public async Task<IActionResult> ExportRepairMaintenanceAsync([FromQuery] AssetRepairMaintenanceRequestFilterDto filter)
        {
            var fileBytes = await repairMaintenance.ExportRepairMaintenanceAsync(filter);
            var fileName = $"Repair_Maintenance_Export_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }



 
    }
}

