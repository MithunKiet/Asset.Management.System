using AspNetCore.Reporting;
using Microsoft.AspNetCore.Mvc;

using System.Collections.Generic;
using System.IO;

namespace AMS.API.Controllers.V1
{

    public class ReportTestController : BaseAPIV1Controller
    {

        [HttpGet("product-report")]
        public IActionResult GetProductReport()
        {
            // Load the RDLC report file
            string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "RDLC", "SampleReport.rdlc");
            LocalReport report = new LocalReport(reportPath);

            // Add your data source
            var data = new List<MyData> {
            new MyData { Id = 1, Name = "John" },
            new MyData { Id = 2, Name = "Jane" }
                                               };

            report.AddDataSource("MyDataSet", data); // Use your actual dataset name from the RDLC

            // Render report to PDF
            var result = report.Execute(RenderType.Pdf, 1, null);

            return File(result.MainStream, "application/pdf", "SampleReport.pdf");
        }


        //private List<Product> GetProducts()
        //{
        //    return new List<Product>
        //{
        //    new Product { Id = 1, Name = "Item A", Price = 10 },
        //    new Product { Id = 2, Name = "Item B", Price = 20 }
        //};
        //}

        public class MyData
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }


    }
}
