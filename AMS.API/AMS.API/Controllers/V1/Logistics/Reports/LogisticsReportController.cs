using AMS.API.Extensions;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Entities.Views.Logistics.TransferAsset;
using AMS.Model.Pagging;
using AMS.Model.Pagging.Logistics;
using AMS.Service.IRepository.Logistics.Reports;
using AMS.Service.Repository.Logistics;
using AMS.Service.Repository.Logistics.Reports;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1.Logistics.Reports
{
    [Route("api/v{version:apiVersion}/logistics/reports")]
    public class LogisticsReportController(IAmortizationReportService amortizationReport,ITransferReportService transferReport ,IRepairMaintenanceReportService rmReport, IAssetDisposalReportService assetDisposalReportService) : BaseAPIV1Controller
    {
        #region Amortization
        [HttpGet("amortization")]
        public async Task<IActionResult> GetPaginatedAmortizationRequestsAsync([FromQuery] AmortizationParams @params)
        {
            var inventories = await amortizationReport.GetPaginatedAmortizationRequestsAsync(@params, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }
        
        [HttpGet("amortization/excel-export")]
        public async Task<IActionResult> AmortizationExcelExportAsync([FromQuery] AmortizationParams @params)
        {
            var fileContents = await amortizationReport.AmortizationExcelExportAsync(@params);
            var fileName = $"AmortizationReport_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion


        #region Repair and Maintenance
        [HttpGet("repair-maintenance")]
        public async Task<IActionResult> GetPaginatedRepairMaintenanceAsync([FromQuery] RepairMaintenanceParam @params)
        {
            var inventories = await rmReport.GetPaginatedRepairMaintenanceAsync(@params);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpGet("repair-maintenance/excel-export")]
        public async Task<IActionResult> RepairMaintenanceExcelExportAsync([FromQuery] RepairMaintenanceParam @params)
        {
            var fileContents = await rmReport.RepairMaintenanceExcelExportAsync(@params);
            var fileName = $"AmortizationReport_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion

        #region Disposal
        [HttpGet("disposal")]
        public async Task<IActionResult> FetchAssetDisposalReportAsync([FromQuery] DisposalParams @params)
        {
            var inventories = await assetDisposalReportService.GetPaginatedDisposalRequestsAsync(@params);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpGet("disposal/excel-export")]
        public async Task<IActionResult> ExportDisposalReportAsync([FromQuery] DisposalParams filter)
        {
            var fileBytes = await assetDisposalReportService.DisposalExcelExportAsync(filter);
            var fileName = $"DisposalExport_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion


        #region Transfer
        [HttpGet("transfer-report")]
        public async Task<IActionResult> TransferReport([FromQuery] TransferReportParams @params)
        {
            var inventories = await transferReport.GetPaginatedTransferReportRequestsAsync(@params);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }
        [HttpGet("transfer-report/excel-export")]
        public async Task<IActionResult> TransferReportExcelExportAsync([FromQuery] TransferReportParams @params)
        {
            var fileContents = await transferReport.TransferReportExcelExportAsync(@params);
            var fileName = $"TransferReport_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion
    }
}
