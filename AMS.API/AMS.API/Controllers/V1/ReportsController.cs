using AMS.Service.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace AMS.API.Controllers.V1
{

    public class ReportsController(IReportingService reporting, IWebHostEnvironment env) : BaseAPIV1Controller
    {
        private readonly IReportingService _reporting = reporting;
        private readonly IWebHostEnvironment _env = env;

        [AllowAnonymous]
        [HttpGet("{id}/asset-info-pdf")]
        public async Task<IActionResult> GeneratePdfAsync(int id)
        {

            string projectRoot = _env.ContentRootPath;

            var referer = Request.Headers.Referer.FirstOrDefault();
            var pdfBytes = await _reporting.GenerateAssetInfoPdfAsync(referer, id, projectRoot); // Pass an asset ID if needed

            return File(pdfBytes, "application/pdf", "Assetinfo_" + DateTime.Now.Ticks + ".pdf"); // Return file as response

        }
 
        public static DataTable ToDataTable<T>(IEnumerable<T> data)
        {
            var table = new DataTable(typeof(T).Name);
            var properties = typeof(T).GetProperties();

            foreach (var prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);

            foreach (var item in data)
            {
                var row = table.NewRow();
                foreach (var prop in properties)
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;

                table.Rows.Add(row);
            }

            return table;
        }

    }
    public class InvoiceModel
    {
        public string CustomerName { get; set; }
        public string Product { get; set; }
        public decimal Price { get; set; }
    }

}
