using AMS.API.Helper;
using System.Text.Json;

namespace AMS.API.Extensions
{
    public static class HttpExtension
    { 
        public static void AddPaginationHeader(
        this HttpResponse response,
        int currentPage,
        int itemsPerPage,
        int totalItems,
        int totalPages,
        string referenceNumber = null,
        Dictionary<string, string> extraHeaders = null)
        {
            var paginationHeader = new PaginationHeader(currentPage, itemsPerPage, totalItems, totalPages);
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            // Always add pagination
            response.Headers["Pagination"] = JsonSerializer.Serialize(paginationHeader, options);

            var exposeHeaders = new List<string> { "Pagination" };

            // Add Reference Number if provided
            if (!string.IsNullOrWhiteSpace(referenceNumber))
            {
                response.Headers["X-Reference-Number"] = referenceNumber;
                exposeHeaders.Add("X-Reference-Number");
            }

            // Add extra headers if provided
            if (extraHeaders != null)
            {
                foreach (var kvp in extraHeaders)
                {
                    response.Headers[kvp.Key] = kvp.Value;
                    exposeHeaders.Add(kvp.Key);
                }
            }

            // Expose all headers for CORS
            //response.Headers["Access-Control-Expose-Headers"] = string.Join(", ", exposeHeaders);
            response.Headers.AccessControlExposeHeaders = string.Join(", ", exposeHeaders);

        }

    }
}
