using AMS.Model.Entities.IdentityTables;
using AMS.Model.fake;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;


namespace AMS.API.Controllers
{

    public class FakeController : BaseAPIV1Controller
    {
        [AllowAnonymous]
        [HttpGet("get-olympic-data")]
        public IActionResult GetOlympicData()
        {
            var data = ReadOlympicDataFromJson();
            return Ok(data);
        }




        private List<OlympicData> ReadOlympicDataFromJson()
        {
            try
            {
                // Construct file path
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "olympic-winners.json");
                // Read all text from the file
                string fileContent = System.IO.File.ReadAllText(filePath);
                // Deserialize JSON to a list of OlympicData
                var olympicDataList = JsonSerializer.Deserialize<List<OlympicData>>(fileContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true, // Handles case insensitivity for JSON property names
                    WriteIndented = true, // Optional: Makes output pretty if you serialize back
                    AllowTrailingCommas = true // Allows trailing commas in JSON
                });

                return olympicDataList ?? new List<OlympicData>(); // Return empty list if deserialization fails
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return new List<OlympicData>(); // Return an empty list on error
            }
        }
    }
}
