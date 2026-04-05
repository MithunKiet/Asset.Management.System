using AMS.Model.Dto;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers
{
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")]
    //[EnableCors("AllowMyOrigin")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BaseAPIV1Controller : ControllerBase
    {
        //protected IdentityContextDto ContextDto => new()
        //{
        //    UserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"),
        //    OrganizationId = int.Parse(User.FindFirst("organizationid")?.Value ?? "0"),
        //    DepartmentId = int.Parse(User.FindFirst("departmentid")?.Value ?? "0"),
        //    WarehouseId = int.Parse(User.FindFirst("warehouseId")?.Value ?? "0"),
        //    Roles = [.. User.Claims
        //.Where(c => c.Type == ClaimTypes.Role || c.Type.Equals("role", StringComparison.OrdinalIgnoreCase))
        //.Select(c => c.Value)]
        //};
    }
}
