// System namespaces
using AMS.DataAccess.Data;
// Application-specific namespaces
using AMS.Model.Dto;
using AMS.Model.Dto.AuthDto;
using AMS.Model.Entities.IdentityTables;
using AMS.Model.Enums;
using AMS.Model.Settings;
using AMS.Service.IRepository;
using DocumentFormat.OpenXml.InkML;
// Microsoft namespaces
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Data.Entity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;



namespace AMS.Service.Repository
{
    public class TokenService : ITokenService
    {
        private readonly SymmetricSecurityKey _key;
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _config;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly JwtSettings _jwtSettings;
        private readonly ApplicationDbContext _context;

        // private readonly IWebHostEnvironment _env;

        public TokenService(ApplicationDbContext context, IConfiguration config, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IOptions<JwtSettings> jwtSettings)
        {
            _context = context;
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JWT:Secret"]));
            _userManager = userManager;
            _roleManager = roleManager;
            _config = config;
            _jwtSettings = jwtSettings.Value;
        }
        public async Task<JwtTokenDto> CreateToken(AppUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var role = await _roleManager.FindByNameAsync(roles[0]);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.NameId, user.Id.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, user.UserName),
                new("organizationId", user.OrganizationId.ToString()),
                new("divisionId", user.DivisionId.ToString()),
                new("departmentId", user.DepartmentId.ToString()),
                new("regionid", user.RegionId.ToString()),
                new("branchid", user.BranchId.ToString()),
                new("roleId", role.Id.ToString())
            };
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);
            _ = int.TryParse(_config["JWT:TokenValidityInMinutes"], out int tokenValidityInMinutes);
            tokenValidityInMinutes = GetTokenValidityInMinutes(roles, tokenValidityInMinutes);

            var tokenDiscriptor = new SecurityTokenDescriptor
            {
                Issuer = _jwtSettings.ValidIssuers[0],
                Audience = _jwtSettings.ValidAudiences[0],
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(tokenValidityInMinutes),
                SigningCredentials = creds
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDiscriptor);
            _ = int.TryParse(_config["JWT:RefreshTokenValidityInDays"], out int refreshTokenValidityInDays);
            return new JwtTokenDto { Token = tokenHandler.WriteToken(token), ValidFrom = token.ValidFrom, ValidTo = token.ValidTo, RefreshToken = GenerateRefreshToken(), RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(refreshTokenValidityInDays) };
        }

        public async Task<AuthDto> CreateTokenV1(AppUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var role = await _roleManager.FindByNameAsync(roles[0]);
            var result = _context.V_UserWarehouseMappings.Where(o => o.UserId == user.Id).Select(s => new
            {
                s.WarehouseId,
                s.RegionId
            }).FirstOrDefault();
            string organization = _context.OrganizationMasters.Where(o => o.Id == user.OrganizationId).Select(s => s.Name).FirstOrDefault();
            string department = _context.DepartmentMasters.Where(o => o.Id == user.DepartmentId).Select(s => s.Name).FirstOrDefault();

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.NameId, user.Id.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, user.UserName),
                new("organizationId", user.OrganizationId.ToString()),
                new("organization", organization),
                new("departmentId", user.DepartmentId.ToString()),
                new("department",department),
                new("regionId", user.RegionId.ToString()),
                new("branchId", user.BranchId.ToString()),
                new("warehouseId", result?.WarehouseId.ToString()?? "0"),
                new("warehouseRegionId", result?.RegionId.ToString()?? "0"),
                new("roleId", role.Id.ToString())
            }; 
            claims.AddRange(roles.Select(r => new Claim("roles", r)));
            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);
            _ = int.TryParse(_config["JWT:TokenValidityInMinutes"], out int tokenValidityInMinutes);
            tokenValidityInMinutes = GetTokenValidityInMinutes(roles, tokenValidityInMinutes);

            var tokenDiscriptor = new SecurityTokenDescriptor
            {
                Issuer = _jwtSettings.ValidIssuers[0],
                Audience = _jwtSettings.ValidAudiences[0],
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(tokenValidityInMinutes),
                SigningCredentials = creds
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDiscriptor);
            _ = int.TryParse(_config["JWT:RefreshTokenValidityInDays"], out int refreshTokenValidityInDays);
            return new AuthDto { AuthToken = tokenHandler.WriteToken(token), ExpiresIn = token.ValidFrom, RefreshToken = GenerateRefreshToken() };
        }

        private static int GetTokenValidityInMinutes(IList<string> roles, int defaultTokenValidityInMinutes)
        {
            if (roles.Any(r => string.Equals(r, "SystemAdministrator", StringComparison.OrdinalIgnoreCase)
                            || string.Equals(r, "SuperAdmin", StringComparison.OrdinalIgnoreCase)))
            {
                return 60;
            }

            return defaultTokenValidityInMinutes;
        }

        private static string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

    }

}
