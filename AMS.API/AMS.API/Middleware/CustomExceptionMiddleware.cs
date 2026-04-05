using AMS.Service.IRepository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Security.Claims;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace AMS.API.Middleware
{
    public class CustomExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CustomExceptionMiddleware> _logger;
        private readonly string _connectionString;
        private readonly IHostEnvironment _env;

        public CustomExceptionMiddleware(
            RequestDelegate next,
            ILogger<CustomExceptionMiddleware> logger,
            IConfiguration config,
            IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
            _connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public async Task Invoke(HttpContext context)
        {
            // 1️⃣ Capture request body BEFORE pipeline
            if (context.Request.ContentLength > 0 &&
                context.Request.ContentType?.Contains("application/json") == true)
            {
                context.Items["RequestBody"] = await ReadRequestBodyAsync(context);
            }

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await LogAsync(ex, context);
                _logger.LogError(ex, "Unhandled exception");

                await HandleExceptionAsync(context, ex);
            }
        }

        // --------------------------------------------------
        // Response handling
        // --------------------------------------------------
        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var statusCode = ex switch
            {
                UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                ArgumentException => HttpStatusCode.BadRequest,
                _ => HttpStatusCode.InternalServerError
            };

            var response = new
            {
                StatusCode = (int)statusCode,
                Message = ex.Message
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            return context.Response.WriteAsync(JsonConvert.SerializeObject(response));
        }

        // --------------------------------------------------
        // DB logging
        // --------------------------------------------------
        private async Task LogAsync(Exception ex, HttpContext context)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("SP_LogError", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@LogLevel", GetLogLevel(ex));
            cmd.Parameters.AddWithValue("@Message", ex.Message);
            cmd.Parameters.AddWithValue("@StackTrace", ex.StackTrace ?? "");
            cmd.Parameters.AddWithValue("@Source", ex.Source ?? "");
            cmd.Parameters.AddWithValue("@Path", context.Request.Path.ToString());
            cmd.Parameters.AddWithValue("@Method", context.Request.Method);
            cmd.Parameters.AddWithValue("@QueryString", context.Request.QueryString.ToString());
            cmd.Parameters.AddWithValue("@Body", MaskSensitiveData(context.Items["RequestBody"]?.ToString()));
            cmd.Parameters.AddWithValue("@UserId", GetUserId(context) ?? 0);
            cmd.Parameters.AddWithValue("@UserName", GetUserName(context));
            cmd.Parameters.AddWithValue("@Machine", Environment.MachineName);
            cmd.Parameters.AddWithValue("@Environment", _env.EnvironmentName);
            cmd.Parameters.AddWithValue("@CorrelationId", GetCorrelationId(context));
            cmd.Parameters.AddWithValue("@IpAddress", context.Connection.RemoteIpAddress?.ToString());

            await cmd.ExecuteNonQueryAsync();
        }

        // --------------------------------------------------
        // Helpers
        // --------------------------------------------------
        private static string GetLogLevel(Exception ex) => ex switch
        {
            SqlException => "SQL",
            UnauthorizedAccessException => "Security",
            ArgumentException => "Warning",
            NullReferenceException => "Critical",
            _ => "Error"
        };

        private static int? GetUserId(HttpContext context)
        {
            var id = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(id, out var result) ? result : null;
        }

        private static string GetUserName(HttpContext context)
            => context.User?.Identity?.Name ?? "Anonymous";

        private static string GetCorrelationId(HttpContext context)
        {
            if (context.Request.Headers.TryGetValue("X-Correlation-Id", out var cid))
                return cid.ToString();

            var generated = Guid.NewGuid().ToString();
            context.Response.Headers["X-Correlation-Id"] = generated;
            return generated;
        }

        private static async Task<string> ReadRequestBodyAsync(HttpContext context)
        {
            context.Request.EnableBuffering();

            using var reader = new StreamReader(
                context.Request.Body,
                leaveOpen: true);

            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            return body;
        }

        // --------------------------------------------------
        // Mask sensitive fields
        // --------------------------------------------------
        private static string MaskSensitiveData(string? body)
        {
            if (string.IsNullOrWhiteSpace(body))
                return "";

            try
            {
                var json = JToken.Parse(body);

                var sensitiveKeys = new[]
                {
                "password", "otp", "token", "accessToken", "refreshToken"
            };

                Mask(json, sensitiveKeys);
                return json.ToString(Formatting.None);
            }
            catch
            {
                return body; // non-JSON fallback
            }
        }

        private static void Mask(JToken token, string[] keys)
        {
            if (token is JObject obj)
            {
                foreach (var prop in obj.Properties())
                {
                    if (keys.Any(k => prop.Name.Equals(k, StringComparison.OrdinalIgnoreCase)))
                        prop.Value = "***";
                    else
                        Mask(prop.Value, keys);
                }
            }
            else if (token is JArray arr)
            {
                foreach (var item in arr)
                    Mask(item, keys);
            }
        }
    }
}
