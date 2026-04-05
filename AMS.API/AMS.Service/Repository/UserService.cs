using AMS.DataAccess.Data;
using AMS.DataAccess.Functions;
using AMS.Model.Dto;
using AMS.Model.Dto.MappingDto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Entities.IdentityTables;
using AMS.Model.Entities.Mapping;
using AMS.Model.Enums;
using AMS.Model.Exceptions;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.Helper.Excel;
using AMS.Service.Helper.Extension;
using AMS.Service.IRepository;
using AMS.Service.Utilities;
using AutoMapper;
using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Data;
using System.Runtime.Intrinsics.X86;


namespace AMS.Service.Repository
{
    public class UserService(ApplicationDbContext context,
        IMapper mapper,
        IConfiguration config,
        UtilityService utilityService,
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager, IdentityContextDto identityContext, BulkInsertUtility bulkInsertUtility) : IUserService
    {
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly RoleManager<AppRole> _roleManager = roleManager;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly ApplicationDbContext _context = context;
        private readonly BulkInsertUtility _bulkInsertUtility = bulkInsertUtility;
        private readonly IConfiguration _config = config;
        private readonly IMapper _mapper = mapper;


        #region Create User 
        public async Task<Response<object>> CreateUserAsync(CreateUserDto userDto, int createdBy)
        {
            var creator = await _utilityService.GetUserByIdAsync(createdBy.ToString())
                ?? throw new ApiException("Creator not found.");




            if (userDto.ApplicationUserRole.ToLower() == "departmenthead")
            {
                var hasDepartmentHOD = await GetDepartmentHODAsync(userDto.Id.ToString(), userDto.DepartmentId.Value);

                if (hasDepartmentHOD != null)
                {
                    var roleNames = string.Join(", ",
                        hasDepartmentHOD.UserRoles
                            .Where(ur => ur.Role != null)
                            .Select(ur => ur.Role.Name)
                    );

                    return new Response<object>(
                        null,
                        false,
                        $"Creation failed. {hasDepartmentHOD.FirstName} {hasDepartmentHOD.LastName} is already assigned as {roleNames} for this department."
                    );
                }
            }


            if (userDto.Id > 0)
            {
                var updateResult = await UpdateExistingUserAsync(userDto);

                await MapUserToDepartment(userDto);
                await MapUserToWarehouse(userDto);
                return updateResult;
            }

            var createResult = await CreateNewUserAsync(userDto, creator.OrganizationId.Value);

            // Only proceed if user created successfully
            if (!createResult.IsSucceeded)
            {
                // This is a safeguard, ideally CreateNewUserAsync should already handle this
                throw new ApiException("User creation failed.");
            }

            // Fetch newly created user to get its Id for mapping
            var createdUser = await _userManager.FindByNameAsync(userDto.PersonalEmail);
            if (createdUser == null)
                throw new ApiException("Failed to fetch created user.");

            await MapUserToDepartment(userDto);


            if (userDto.Grouping.Count() > 0)
            {
                await MapUserToGroupsAsync(userDto, createdUser.Id);
            }



            return new Response<object>(null, true, "User created successfully.");
        }

        private async Task<Response<object>> MapUserToGroupsAsync(CreateUserDto userDto, int userId)
        {
            // Delete existing mappings for this user
            var existingMappings = await _context.UserGroupEmailMappings
                .Where(u => u.UserId == userId)
                .ToListAsync();

            if (existingMappings.Any())
            {
                _context.UserGroupEmailMappings.RemoveRange(existingMappings);
                await _context.SaveChangesAsync(); // Save deletions first
            }

            if (userDto.Grouping != null && userDto.Grouping.Any())
            {
                var newMappings = userDto.Grouping.Select(groupId => new UserGroupEmailMapping
                {
                    UserId = userId,
                    UserGroupDirectoryId = groupId
                }).ToList();

                await _context.UserGroupEmailMappings.AddRangeAsync(newMappings);
                await _context.SaveChangesAsync(); // Save inserts
            }

            return new Response<object>(null, true, "User groups updated successfully.");



        }

        private async Task<Response<object>> UpdateExistingUserAsync(CreateUserDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.Id.ToString())
                ?? throw new ApiException("User not found.");

            MapUserFields(user, dto);
            await MapUserToGroupsAsync(dto, user.Id);
            user.SecurityStamp = Guid.NewGuid().ToString();
            var response = await _userManager.UpdateAsync(user);
            await UpdateUserRolesAsync(user, dto.ApplicationUserRole);
            return new Response<object>(null, true, "User updated successfully.");
        }

        private async Task<Response<object>> CreateNewUserAsync(CreateUserDto dto, int organizationId)
        {
            if (await _userManager.FindByNameAsync(dto.PersonalEmail) != null)
                throw new ApiException($"Email ID '{dto.PersonalEmail}' is already taken.");

            var user = BuildNewUser(dto, organizationId);

            try
            {
                var response = await _userManager.CreateAsync(user, "Haier@2024");
                if (response.Succeeded)
                {
                    UserWarehouseMapping userWarehouse = new UserWarehouseMapping
                    {
                        UserId = user.Id,
                        WarehouseId = dto.WarehouseId.Value
                    };
                    _context.UserWarehouseMappings.Add(userWarehouse);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    ThrowIdentityException(response);
                }
            }
            catch (DbUpdateException ex) when (IsUniqueKeyViolation(ex, "UQ_Users_WorkdayId"))
            {
                throw new ApiException($"Workday ID '{dto.WorkdayId}' already exists.");
            }
            catch (DbUpdateException ex) when (IsUniqueKeyViolation(ex, "UQ_Users_EmployeeCode"))
            {
                throw new ApiException($"Employee Code '{dto.EmployeeCode}' already exists.");
            }

            await UpdateUserRolesAsync(user, dto.ApplicationUserRole);
            return new Response<object>(null, true, "User created successfully.");
        }

        private static AppUser BuildNewUser(CreateUserDto dto, int organizationId)
        {
            var user = new AppUser();
            MapUserFields(user, dto);
            user.UserName = dto.PersonalEmail;
            user.Email = dto.PersonalEmail;
            user.IsActive = true;
            user.EmailConfirmed = true;
            user.OrganizationId = organizationId;
            return user;
        }

        private static void MapUserFields(AppUser user, CreateUserDto dto)
        {
            user.EmployeeCode = dto.EmployeeCode;
            user.WorkdayId = dto.WorkdayId;
            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Gender = dto.Gender;
            user.PersonalPhoneNumber = dto.PersonalPhoneNumber;
            user.PersonalEmail = dto.PersonalEmail;
            user.Grade = dto.Grade;
            user.NewExternalPosition = dto.NewExternalPosition;
            user.RegionId = dto.RegionId;
            user.BranchId = dto.BranchId;
            user.DivisionId = dto.DivisionId;
            user.DepartmentId = dto.DepartmentId;
            user.DesignationId = dto.DesignationId;
            user.ReportingUserId = dto.ReportingUserId;
            user.LocationId = dto.LocationId;
            user.PayRoleType = Convert.ToInt32(dto.PayRoleType);
            user.DOJ = dto.DOJ;
            user.PreviouslyHeldBy = dto.PreviouslyHeldBy;
            user.LicenseTypeId = dto.LicenseTypeId;

            user.UserName = dto.PersonalEmail;
            user.Email = dto.PersonalEmail;
        }

        private async Task UpdateUserRolesAsync(AppUser user, string applicationUserRole)
        {
            var roleName = (await _roleManager.FindByNameAsync(applicationUserRole))?.Name
                ?? throw new ApiException("Invalid role.");

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, roles);
                if (!removeResult.Succeeded)
                    ThrowIdentityException(removeResult);
            }

            var addResult = await _userManager.AddToRoleAsync(user, roleName);
            if (!addResult.Succeeded)
                ThrowIdentityException(addResult);
        }

        private static bool IsUniqueKeyViolation(DbUpdateException ex, string constraintName)
            => ex.InnerException?.Message.Contains(constraintName) == true;

        private static void ThrowIdentityException(IdentityResult result)
        {
            var error = result.Errors.FirstOrDefault()?.Description ?? "Identity operation failed.";
            throw new ApiException(error);
        }

        private async Task<bool> MapUserToDepartment(CreateUserDto user)
        {
            if (user.DepartmentId == 0)
                return false; // No mapping needed if DepartmentId is empty

            // Check if mapping already exists
            var existingMapping = await _context.UserDepartmentMappings
                .FirstOrDefaultAsync(x => x.UserId == user.Id && x.DepartmentId == user.DepartmentId);

            if (existingMapping != null)
                return true; // Already mapped

            // Insert new mapping
            var mapping = new UserDepartmentMapping
            {
                UserId = user.Id,
                DepartmentId = user.DepartmentId.Value
            };

            _context.UserDepartmentMappings.Add(mapping);
            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<bool> MapUserToWarehouse(CreateUserDto user)
        {
            // Delete existing mappings first
            var existingMappings = _context.UserWarehouseMappings
                .Where(x => x.UserId == user.Id);

            _context.UserWarehouseMappings.RemoveRange(existingMappings);

            // Add new mapping
            UserWarehouseMapping userWarehouse = new UserWarehouseMapping
            {
                UserId = user.Id,
                WarehouseId = user.WarehouseId.Value
            };

            _context.UserWarehouseMappings.Add(userWarehouse);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<AppUser> GetDepartmentHODAsync(string userId, int departmentId)
        {
            // Safely parse userId to integer
            if (!int.TryParse(userId, out int currentUserId))
                return null;

            // Fetch the HOD user from the same department with RoleId = 3 (DepartmentHead)
            var departmentHOD = await _context.Users
                .AsNoTracking()
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Where(u =>
                    u.DepartmentId == departmentId && u.OrganizationId == _identityContext.OrganizationId &&
                    u.IsActive &&
                    !u.IsDeleted &&
                    u.UserRoles.Any(ur => ur.RoleId == 4))
                .FirstOrDefaultAsync();

            // Exclude if the HOD is the current user
            if (departmentHOD?.Id == currentUserId)
                return null;

            return departmentHOD;
        }



        #endregion

        private string GenerateUnique9DigitCode(HashSet<string> existingCodes)
        {
            var random = new Random();
            string newCode;

            do
            {
                newCode = random.Next(100000000, 1000000000).ToString();
            }
            while (existingCodes.Contains(newCode));

            // Add the newly generated code to the set so it's reserved
            existingCodes.Add(newCode);
            return newCode;
        }

        public async Task<Response<object>> SeedUserAsync(int createdBy)
        {
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                string sql = @"SELECT 
                             DISTINCT Seed.WorkdayId,
                             Seed.EmployeeCode EmployeeCode,
                             Seed.FirstName,
                             Seed.LastName,
                             Seed.Gender,
                             Seed.MobileNumber PersonalPhoneNumber,
                             Seed.UserName,
                             NULL Grade,
                             0 NewExternalPosition,
                             Seed.Organization,
                             OM.Id AS OrganizationId,
                             Seed.RegionName,
                             RM.Id AS RegionId,
                             Seed.BranchName,
                             BM.Id AS BranchId,
                             Seed.LocationName AS Location,
                             LM.Id AS LocationId,
                             Seed.DepartmentName,
                             DM.Id AS DepartmentId,
                             Seed.DesignationName,
                             DGM.Id AS DesignationId,
                             0 ReportingUserWorkDayId,
				             1 PayRoleType
                             FROM ByMonojNIP Seed
                             LEFT JOIN AspNetUsers AS ANU ON CAST(Seed.EmployeeCode AS NVARCHAR(150)) = ANU.EmployeeCode
                             LEFT JOIN OrganizationMasters OM ON Seed.Organization = OM.Name
                             LEFT JOIN DepartmentMasters DM ON Seed.DepartmentName = DM.Name AND DM.IsActive = 1
                             LEFT  JOIN RegionMasters RM ON Seed.RegionName = RM.Name
                             LEFT JOIN BranchMasters BM ON Seed.BranchName = BM.Name
                             LEFT JOIN LocationMasters LM ON Seed.LocationName = LM.Name
                             LEFT  JOIN DesignationMasters DGM ON Seed.DesignationName = DGM.Name
             WHERE Seed.UserName NOT IN (SELECT UserName FROM AspNetUsers) AND Seed.UserName IS NOT NULL;
                  ";

                var seedUsers = (await connection.QueryAsync<AppUser>(sql)).ToList();

                foreach (var user in seedUsers)
                {
                    try
                    {
                        var existingEmployeeCodes = (await connection.QueryAsync<string>(
                                "SELECT EmployeeCode FROM AspNetUsers"
                            )).ToHashSet();

                        //// Check and assign WorkdayId if missing
                        //if (user.WorkdayId == default(float))
                        //{
                        //    user.WorkdayId = GenerateUnique9DigitCode(existingEmployeeCodes);
                        //}

                        // Check and assign EmpCode if missing
                        if (string.IsNullOrWhiteSpace(user.EmployeeCode))
                        {
                            user.EmployeeCode = GenerateUnique9DigitCode(existingEmployeeCodes);
                        }

                        // Normalize user data
                        user.UserName = user.UserName?.ToLower()?.Trim();
                        user.Email = user.UserName;
                        user.EmailConfirmed = true;
                        user.PhoneNumber = user.PersonalPhoneNumber;
                        user.NewExternalPosition = user.NewExternalPosition;

                        // Parse FirstName and LastName
                        var nameParts = (user.FirstName ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        user.FirstName = nameParts.Length > 0 ? nameParts[0] : user.FirstName;
                        user.LastName = nameParts.Length > 1 ? nameParts[1] : user.LastName ?? "";

                        // Create user
                        var userCreationResult = await _userManager.CreateAsync(user, "Haier,123");

                        if (!userCreationResult.Succeeded)
                        {
                            Console.WriteLine($"❌ Error creating user '{user.UserName}': {string.Join(", ", userCreationResult.Errors.Select(e => e.Description))}");
                            continue; // Skip to next user
                        }

                        // Assign role
                        var roleAssignmentResult = await _userManager.AddToRoleAsync(user, "EndUser");

                        if (!roleAssignmentResult.Succeeded)
                        {
                            Console.WriteLine($"❌ Error assigning role to '{user.UserName}': {string.Join(", ", roleAssignmentResult.Errors.Select(e => e.Description))}");
                            continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Exception while processing user '{user.UserName}': {ex.Message}");
                        continue;
                    }
                }


            }
            return new Response<object>(null, true, message: "Users seeded and roles assigned successfully.");
        }

        public async Task<Response<List<BranchDto>>> GetBranchByLocationIdAsync(int locationId)
        {
            var branchs = await _context.BranchLocationMappings
                        .Where(blm => blm.LocationId == Convert.ToInt32(locationId))
                        .Join(_context.BranchMasters,
                                  blm => blm.BranchId,
                                  bm => bm.Id,
                                  (blm, bm) => new BranchDto
                                  {
                                      Name = bm.Name,
                                      Id = bm.Id
                                  }).ToListAsync();
            var message = branchs.Count != 0 ? $"Number of branchs(s) found: {branchs.Count}" : "No branchs found.";
            return new Response<List<BranchDto>>(branchs, branchs.Count != 0, message: "No of Count found");
        }

        public async Task<Response<List<RegionDto>>> GetRegionByBranchIdAsync(int branchId)
        {
            var result = from bm in _context.BranchMasters
                         join rm in _context.RegionMasters on bm.RegionId equals rm.Id
                         where bm.Id == Convert.ToInt32(branchId)
                         select new RegionDto
                         {
                             Id = rm.Id,
                             Name = rm.Name
                         };

            var regions = await result.ToListAsync();
            var message = regions.Count != 0 ? $"Number of branchs(s) found: {regions.Count}" : "No regions found.";
            return new Response<List<RegionDto>>(regions, regions.Count != 0, message: "No of Count found");
        }

        public async Task<Response<List<DepartmentDto>>> GetDepartmentAsync()
        {
            var departmentIds = await _context.OrganizationDepartmentMappings
           .Where(o => o.OrganizationId == _identityContext.OrganizationId)
           .Select(o => o.DepartmentId)
           .ToListAsync();                            // EF Core’s async list pull :contentReference[oaicite:0]{index=0}

            // 2. Fetch only those departments whose Id is in our list
            var result = await _context.DepartmentMasters
                .Where(dm => departmentIds.Contains(dm.Id))  // correct LINQ-CanTranslate IN-clause :contentReference[oaicite:1]{index=1}
                .Select(dm => new DepartmentDto
                {
                    Id = dm.Id,
                    Name = dm.Name
                })
                .ToListAsync();


            var message = result.Count > 0 ? $"Found {result.Count} department(s)" : "No departments found.";
            return new Response<List<DepartmentDto>>(result, result.Count > 0, message);
        }

        public async Task<Response<List<DesignationDto>>> GetDesignationByDepartmentIdAsync(int departmentId)
        {
            var result = (from dm in context.DepartmentMasters
                          join ddm in context.DesignationDepartmentMappings on dm.Id equals ddm.DepartmentId
                          join dem in context.DesignationMasters on ddm.DesignationId equals dem.Id
                          where dm.Id == Convert.ToInt32(departmentId)
                          select new DesignationDto
                          {
                              Id = dem.Id,
                              Name = dem.Name
                          });

            var designation = await result.ToListAsync();
            var message = designation.Count != 0 ? $"Number of designation(s) found: {designation.Count}" : "No designations found.";
            return new Response<List<DesignationDto>>(designation, designation.Count != 0, message: "No of Count found");

        }

        public async Task<Response<List<CreateUserDto>>> GetReportingToAsync(int departmentId)
        {
            // Step 1: Get user IDs mapped to the department
            var userIdsInDepartment = await _context.UserDepartmentMappings
                .Where(m => m.DepartmentId == departmentId)
                .Select(m => m.UserId)
                .ToListAsync();

            // Step 2: Preload designation lookup to avoid N+1 queries
            var designationDict = await _context.DesignationMasters
                .Where(d => !d.IsDeleted)
                .ToDictionaryAsync(d => d.Id, d => d.Name);

            // Step 3: Get all relevant users in a single query with proper joins
            var users = await _userManager.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Where(u =>
                    u.OrganizationId == _identityContext.OrganizationId &&
                    u.IsActive &&
                    !u.IsDeleted &&
                    (
                        // Organization Managers from same organization
                        u.UserRoles.Any(r => r.Role.Name == "OrganizationManager") ||
                        // Department Heads from the specified department
                        (userIdsInDepartment.Contains(u.Id) && u.UserRoles.Any(r => r.Role.Name == "DepartmentHead")) ||
                        // All users from the specified department
                        u.DepartmentId == departmentId
                    )
                )
                .AsNoTracking()
                .Select(u => new
                {
                    u.Id,
                    u.FirstName,
                    u.LastName,
                    u.EmployeeCode,
                    u.DesignationId,
                    IsOrgManager = u.UserRoles.Any(r => r.Role.Name == "OrganizationManager"),
                    IsDeptHead = u.UserRoles.Any(r => r.Role.Name == "DepartmentHead")
                })
                .ToListAsync();

            // Step 4: Map to DTOs and apply ordering (OrgManagers first, then DeptHeads, then others)
            var result = users
                .Distinct()
                .Select(u => new CreateUserDto
                {
                    Id = u.Id,
                    FirstName = $"{u.FirstName} {u.LastName}",
                    EmployeeCode = u.EmployeeCode,
                    DesignationName = u.DesignationId.HasValue && designationDict.ContainsKey(u.DesignationId.Value)
                        ? designationDict[u.DesignationId.Value]
                        : null
                })
                .OrderByDescending(u => users.First(x => x.Id == u.Id).IsOrgManager)
                .ThenByDescending(u => users.First(x => x.Id == u.Id).IsDeptHead)
                .ThenBy(u => u.FirstName)
                .ToList();

            // Step 5: Return response
            var message = result.Any()
                ? $"Found {result.Count} user(s)"
                : "No users found.";

            return new Response<List<CreateUserDto>>(result, result.Any(), message);
        }


        public async Task<Response<int>> GetEmployeeCodeAsync()
        {
            var result = await _userManager.Users.Where(r => r.PayRoleType == 0).ToListAsync();
            var message = result.Count > 0 ? $"Found {result.Count} user(s)" : "No users found.";
            return new Response<int>(result.Count + 1, result.Count > 0, message);
        }

        public async Task<Response<object>> GenerateNewEmployeeCodeAsync()
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@OrganizationId", _identityContext.OrganizationId, DbType.Int32);
            queryParameters.Add("@NewEmployeeCode", dbType: DbType.String, direction: ParameterDirection.Output, size: 56);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            await connection.ExecuteAsync(
                "SP_GetNewEmployeeCode",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            // Retrieve the output parameter value
            var newEmployeeCode = queryParameters.Get<string>("@NewEmployeeCode");

            // Assuming you want to return newEmployeeCode in the Response
            // You might want to adjust Response<object> to Response<string> if possible
            return new Response<object>(newEmployeeCode, newEmployeeCode != null, message: newEmployeeCode != null ? "Employee code generated successfully" : "Failed to generate employee code");
        }

        public async Task<PagedList<ViewAspNetUsersDto>> RetrievePaginatedUserasAsync(UserParams userParams)
        {
            userParams.PageIndex = Math.Max(userParams.PageIndex, 1);
            userParams.PageSize = Math.Max(userParams.PageSize, 10);

            var userDepartment = await _context.V_AspNetUsers
                .Where(u => u.Id == _identityContext.UserId)
                .Select(s => s.DepartmentName)
                .FirstOrDefaultAsync();

            var query = _context.V_AspNetUsers
                .Where(r => !r.IsDeleted && r.OrganizationId == _identityContext.OrganizationId && r.Id != 1)
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.EmployeeCode), r => r.EmployeeCode.Contains(userParams.EmployeeCode))
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.WorkdayId), r => r.WorkdayId.ToString().Contains(userParams.WorkdayId))
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.FirstName), r => r.FirstName.Contains(userParams.FirstName))
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.DepartmentName), r => r.DepartmentName.Contains(userParams.DepartmentName))
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.BranchName), r => r.BranchName.Contains(userParams.BranchName))
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.LocationName), r => r.LocationName.Contains(userParams.LocationName))
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.PersonalEmail), r => r.PersonalEmail.Contains(userParams.PersonalEmail))
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.PersonalPhoneNumber), r => r.PersonalPhoneNumber.Contains(userParams.PersonalPhoneNumber))
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.Gender), r => r.Gender.Contains(userParams.Gender))
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.NewExternalPositionText), r => r.NewExternalPositionText.Contains(userParams.NewExternalPositionText))
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.DesignationName), r => r.DesignationName.Contains(userParams.DesignationName))
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.FullName), r => r.FullName.Contains(userParams.FullName))
                .WhereIf(!string.IsNullOrWhiteSpace(userParams.UserName), r => r.UserName.Contains(userParams.UserName));

            query = !string.IsNullOrEmpty(userParams.Sort)
             ? query.ApplyDynamicSorting(userParams.Sort, (q, field, dir) => ApplyOrdering(q, field, dir, null))
             : query.OrderByDescending(r => r.Id);

            // Apply department-level access control for non-admin users
            if (!_identityContext.Roles.Contains("SystemAdministrator"))
            {
                // Restrict Logistics users to see only their department
                if (!string.IsNullOrWhiteSpace(userDepartment) &&
                    userDepartment.Equals("Logistics", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(q => q.DepartmentId == _identityContext.DepartmentId);
                }
                // Optional: Add restrictions for other departments here if needed
                // else
                // {
                //     // For other non-admin users, restrict to their department(s)
                //     var userDeptIds = await _context.UserDepartmentMappings
                //         .Where(m => m.UserId == _identityContext.UserId)
                //         .Select(m => m.DepartmentId)
                //         .ToListAsync();
                //     
                //     if (userDeptIds.Any())
                //         query = query.Where(q => q.DepartmentId.HasValue && userDeptIds.Contains(q.DepartmentId.Value));
                // }
            }

            var userDtoQuery = query.Select(r => new ViewAspNetUsersDto
            {
                Id = r.Id,
                WorkdayId = r.WorkdayId,
                EmployeeCode = r.EmployeeCode,
                FirstName = r.FirstName,
                LastName = r.LastName,
                Gender = r.Gender,
                PersonalPhoneNumber = r.PersonalPhoneNumber,
                PersonalEmail = r.PersonalEmail,
                ProfilePicture = r.ProfilePicture,
                Grade = r.Grade,
                NewExternalPosition = r.NewExternalPosition,
                NewExternalPositionText = r.NewExternalPositionText,
                OrganizationId = r.OrganizationId,
                Organization = r.Organization,
                RegionId = r.RegionId,
                WarehouseId = r.WarehouseId,
                WarehouseName = r.WarehouseName,
                WarehouseCode = r.WarehouseCode,
                BranchId = r.BranchId,
                DivisionId = r.DivisionId,
                DepartmentId = r.DepartmentId,
                DepartmentName = r.DepartmentName,
                DesignationId = r.DesignationId,
                ReportingUserId = r.ReportingUserId,
                LocationId = r.LocationId,
                LastActive = r.LastActive,
                IsActive = r.IsActive,
                IsRemember = r.IsRemember,
                OTP = r.OTP,
                OTPExpirationTime = r.OTPExpirationTime,
                Remarks = r.Remarks,
                UserName = r.UserName,
                NormalizedUserName = r.NormalizedUserName,
                Email = r.Email,
                NormalizedEmail = r.NormalizedEmail,
                EmailConfirmed = r.EmailConfirmed,
                PasswordHash = r.PasswordHash,
                SecurityStamp = r.SecurityStamp,
                ConcurrencyStamp = r.ConcurrencyStamp,
                PhoneNumber = r.PhoneNumber,
                PhoneNumberConfirmed = r.PhoneNumberConfirmed,
                TwoFactorEnabled = r.TwoFactorEnabled,
                LockoutEnd = r.LockoutEnd,
                LockoutEnabled = r.LockoutEnabled,
                AccessFailedCount = r.AccessFailedCount,
                CreatedBy = r.CreatedBy,
                CreatedDate = r.CreatedDate,
                UpdatedBy = r.UpdatedBy,
                UpdatedDate = r.UpdatedDate,
                LocationName = r.LocationName,
                BranchName = r.BranchName,
                PayRoleType = r.PayRoleType,
                PreviouslyHeldBy = r.PreviouslyHeldBy,
                FullName = r.FullName,
                DesignationName = r.DesignationName,
                ReportingUserDesignationName = r.ReportingUserDesignationName,
                LicenseTypeName = r.LicenseTypeName,
                LicenseTypeId = r.LicenseTypeId,
                DOJ = r.DOJ,
                Roles = _utilityService.GetUserRoles(r.Id), // Ensure this returns List<UserRolesDto>
                UserGroups = GetUserGroupMappingsAsync(_context, r.Id),

            });

            return await PagedList<ViewAspNetUsersDto>.CreateAsync(userDtoQuery, userParams.PageIndex, userParams.PageSize);
        }

        public static List<UserGroupEmailMappingDto> GetUserGroupMappingsAsync(ApplicationDbContext context, int userId)
        {
            return [.. context.V_UserGroupEmailMappings.Where(x => x.UserId == userId && !x.IsDeleted)];
        }

        private static IOrderedQueryable<ViewAspNetUsersDto> ApplyOrdering(IQueryable<ViewAspNetUsersDto> query, string field, string direction, IOrderedQueryable<ViewAspNetUsersDto> orderedQuery = null)
        {
            bool descending = direction == "desc";

            switch (field)
            {
                case "fullname":
                    return orderedQuery == null
                        ? (descending ? query.OrderByDescending(x => x.FullName) : query.OrderBy(x => x.FullName))
                        : (descending ? orderedQuery.ThenByDescending(x => x.FullName) : orderedQuery.ThenBy(x => x.FullName));

                case "departmentname":
                    return orderedQuery == null
                        ? (descending ? query.OrderByDescending(x => x.DepartmentName) : query.OrderBy(x => x.DepartmentName))
                        : (descending ? orderedQuery.ThenByDescending(x => x.DepartmentName) : orderedQuery.ThenBy(x => x.DepartmentName));

                case "employeecode":
                    return orderedQuery == null
                        ? (descending ? query.OrderByDescending(x => x.EmployeeCode) : query.OrderBy(x => x.EmployeeCode))
                        : (descending ? orderedQuery.ThenByDescending(x => x.EmployeeCode) : orderedQuery.ThenBy(x => x.EmployeeCode));

                case "workdayid":
                    return orderedQuery == null
                        ? (descending ? query.OrderByDescending(x => x.WorkdayId) : query.OrderBy(x => x.WorkdayId))
                        : (descending ? orderedQuery.ThenByDescending(x => x.WorkdayId) : orderedQuery.ThenBy(x => x.WorkdayId));

                case "username":
                    return orderedQuery == null
                        ? (descending ? query.OrderByDescending(x => x.UserName) : query.OrderBy(x => x.UserName))
                        : (descending ? orderedQuery.ThenByDescending(x => x.UserName) : orderedQuery.ThenBy(x => x.UserName));

                // Add more cases as needed...

                default:
                    return orderedQuery ?? query.OrderByDescending(x => x.Id);
            }
        }

        public async Task<Response<List<SearchUserDto>>> SearchOrganizationUsersAsync(
           string query, int maxResults = 50, CancellationToken cancellationToken = default)
        {
            return await SearchOrganizationUsersAsync(query, onlyActive: false, maxResults, cancellationToken);
        }

        // Public: returns only active users
        public async Task<Response<List<SearchUserDto>>> SearchOrganizationActiveUsersAsync(
            string query, int maxResults = 50, CancellationToken cancellationToken = default)
        {
            return await SearchOrganizationUsersAsync(query, onlyActive: true, maxResults, cancellationToken);
        }

        // Core method used by both public endpoints
        public async Task<Response<List<SearchUserDto>>> SearchOrganizationUsersAsync(string query, bool onlyActive, int maxResults, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
                return new Response<List<SearchUserDto>>(null, false, "Search query must be at least 2 characters long.");

            query = query.Trim();
            var likePattern = $"%{query}%";

            // get current user's organization id
            var userOrgId = await _context.Users
                .Where(u => u.Id == _identityContext.UserId)
                .Select(u => u.OrganizationId)
                .FirstOrDefaultAsync(cancellationToken);

            if (userOrgId == null)
                return new Response<List<SearchUserDto>>(null, false, "User not found.");

            // optionally restrict to departments mapped to current user
            var deptIds = await _context.UserDepartmentMappings
                .Where(m => m.UserId == _identityContext.UserId)
                .Select(m => m.DepartmentId)
                .ToListAsync(cancellationToken);

            // If you want org-wide search when user has no dept mappings, comment out the next block.
            if (deptIds.Count == 0)
                return new Response<List<SearchUserDto>>(null, false, "User department mapping not found.");

            var q = from u in _context.Users
                    where u.OrganizationId == userOrgId
                          && (!onlyActive || u.IsActive)
                          //&& (u.DepartmentId.HasValue && deptIds.Contains(u.DepartmentId.Value))
                          && (
                              EF.Functions.Like(u.UserName, likePattern) ||
                              EF.Functions.Like(u.EmployeeCode, likePattern) ||
                              (u.WorkdayId != null && EF.Functions.Like(u.WorkdayId.ToString(), likePattern)) ||
                              EF.Functions.Like((u.FirstName + " " + (u.LastName ?? "")), likePattern)
                             )
                    join d in _context.DepartmentMasters on u.DepartmentId equals d.Id into deptJoin
                    from d in deptJoin.DefaultIfEmpty()
                    join b in _context.BranchMasters on u.BranchId equals b.Id into branchJoin
                    from b in branchJoin.DefaultIfEmpty()
                    join l in _context.LocationMasters on u.LocationId equals l.Id into locJoin
                    from l in locJoin.DefaultIfEmpty()
                    join des in _context.DesignationMasters on u.DesignationId equals des.Id into desJoin
                    from des in desJoin.DefaultIfEmpty()
                    orderby u.FirstName, u.LastName
                    select new SearchUserDto
                    {
                        Id = u.Id,
                        EmployeeCode = u.EmployeeCode,
                        WorkdayId = u.WorkdayId,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        UserName = u.UserName,
                        Email = u.Email,
                        Department = d != null ? d.Name : null,
                        Branch = b != null ? b.Name : null,
                        Location = l != null ? l.Name : null,
                        Designation = des != null ? des.Name : null
                    };

            var capped = Math.Max(1, Math.Min(maxResults, 500));
            var users = await q.Take(capped).ToListAsync(cancellationToken);

            return new Response<List<SearchUserDto>>(users, true, $"Found {users.Count} user(s).");
        }

        // Core method used by both public endpoints
        public async Task<Response<List<SearchUserDto>>> GetOrganizationUserByExactMatchAsync(string searchTxt, int maxResults, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(searchTxt) || searchTxt.Trim().Length < 2)
                return new Response<List<SearchUserDto>>(null, false, "Search query must be at least 2 characters long.");

            searchTxt = searchTxt.Trim();
            var likePattern = $"%{searchTxt}%";

            // get current user's organization id
            var userOrgId = await _context.Users
                .Where(u => u.Id == _identityContext.UserId)
                .Select(u => u.OrganizationId)
                .FirstOrDefaultAsync(cancellationToken);

            if (userOrgId == null)
                return new Response<List<SearchUserDto>>(null, false, "User not found.");

            // optionally restrict to departments mapped to current user
            var deptIds = await _context.UserDepartmentMappings
                .Where(m => m.UserId == _identityContext.UserId)
                .Select(m => m.DepartmentId)
                .ToListAsync(cancellationToken);

            // If you want org-wide search when user has no dept mappings, comment out the next block.
            if (deptIds.Count == 0)
                return new Response<List<SearchUserDto>>(null, false, "User department mapping not found.");

            var q =
                from u in _context.Users
                where u.OrganizationId == userOrgId
                      && (u.IsActive)
                      // && (u.DepartmentId.HasValue && deptIds.Contains(u.DepartmentId.Value))
                      && (
                         (u.UserName != null && u.UserName.ToLower() == searchTxt.ToLower()) ||
                      (u.EmployeeCode != null && u.EmployeeCode.ToLower() == searchTxt.ToLower()) ||
                      (u.WorkdayId != null && u.WorkdayId.ToString().ToLower() == searchTxt.ToLower()) ||
                      ((u.FirstName + " " + (u.LastName ?? "")).ToLower() == searchTxt.ToLower())
                         )
                join d in _context.DepartmentMasters on u.DepartmentId equals d.Id into deptJoin
                from d in deptJoin.DefaultIfEmpty()
                join b in _context.BranchMasters on u.BranchId equals b.Id into branchJoin
                from b in branchJoin.DefaultIfEmpty()
                join l in _context.LocationMasters on u.LocationId equals l.Id into locJoin
                from l in locJoin.DefaultIfEmpty()
                join des in _context.DesignationMasters on u.DesignationId equals des.Id into desJoin
                from des in desJoin.DefaultIfEmpty()
                orderby u.FirstName, u.LastName
                select new SearchUserDto
                {
                    Id = u.Id,
                    EmployeeCode = u.EmployeeCode,
                    WorkdayId = u.WorkdayId,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    UserName = u.UserName,
                    Email = u.Email,
                    Department = d != null ? d.Name : null,
                    Branch = b != null ? b.Name : null,
                    Location = l != null ? l.Name : null,
                    Designation = des != null ? des.Name : null
                };

            var capped = Math.Max(1, Math.Min(maxResults, 500));
            var users = await q.Take(capped).ToListAsync(cancellationToken);

            return new Response<List<SearchUserDto>>(users, true, $"Found {users.Count} user(s).");
        }


        public async Task<Response<CreateUserDto>> DeleteUserAsync(int id, int userId)
        {
            var users = await _userManager.Users.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (users == null)
            {
                return new Response<CreateUserDto>(null, false, message: "No user found.");
            }
            users.IsDeleted = true;
            await _context.SaveChangesAsync();
            return new Response<CreateUserDto>(null, true, message: "user deleted successfully.");
        }

        public async Task<byte[]> ExcelExportAsync(UserParams userParams, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);

            var query = BuildUserQuery(userParams, user).OrderByDescending(r => r.Id);
            var createUsers = await query.ToListAsync();

            // 🔹 Preload master data into dictionaries
            var designationDict = await _context.DesignationMasters.ToDictionaryAsync(d => d.Id, d => d.Name);
            var departmentDict = await _context.DepartmentMasters.ToDictionaryAsync(d => d.Id, d => d.Name);
            var branchDict = await _context.BranchMasters.ToDictionaryAsync(b => b.Id, b => b.Name);
            var locationDict = await _context.LocationMasters.ToDictionaryAsync(l => l.Id, l => l.Name);
            var regionDict = await _context.RegionMasters.ToDictionaryAsync(r => r.Id, r => r.Name);
            var licenseDict = await _context.GroupLicenseTypes.ToDictionaryAsync(l => l.Id, l => l.Name);

            // 🔹 Preload reporting and previous user info
            var reportingUserIds = createUsers.Where(u => u.ReportingUserId != null).Select(u => u.ReportingUserId.Value).Distinct().ToList();
            var previousUserIds = createUsers.Where(u => u.PreviouslyHeldBy != null).Select(u => u.PreviouslyHeldBy.Value).Distinct().ToList();

            var reportingUsers = await _userManager.Users
                .Where(u => reportingUserIds.Contains(u.Id))
                .Select(u => new { u.Id, u.FirstName, u.LastName, u.DesignationId })
                .ToDictionaryAsync(u => u.Id);

            var previousUsers = await _userManager.Users
                .Where(u => previousUserIds.Contains(u.Id))
                .Select(u => new { u.Id, u.FirstName, u.LastName, u.EmployeeCode })
                .ToDictionaryAsync(u => u.Id);

            // 🔹 Map to DTO
            var exportList = createUsers.Select(user =>
            {
                reportingUsers.TryGetValue(user.ReportingUserId ?? 0, out var ru);
                previousUsers.TryGetValue(user.PreviouslyHeldBy ?? 0, out var pu);

                //var groupItem = (user.Grouping ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(g => g.Trim()).ToList();
                //var groupItems = context.UserGroupMappings.Where(x => x.UserId == int.Parse(userId) && !x.IsDeleted).Select(r => r.GroupName).ToList();
                return new
                {
                    Status = user.IsActive ? "Active" : "In-Active",
                    user.EmployeeCode,
                    user.WorkdayId,
                    Name = $"{user.FirstName} {user.LastName}",
                    BussinesMailId = user.UserName,
                    MobileNumber = user.PersonalPhoneNumber,
                    Department = departmentDict.GetValueOrDefault(user.DepartmentId ?? 0, ""),
                    HRPosition = designationDict.GetValueOrDefault(user.DesignationId ?? 0, ""),
                    user.Gender,
                    Branch = branchDict.GetValueOrDefault(user.BranchId ?? 0, ""),
                    Location = locationDict.GetValueOrDefault(user.LocationId ?? 0, ""),
                    Region = regionDict.GetValueOrDefault(user.RegionId ?? 0, ""),
                    ReportingManager = ru != null ? $"{ru.FirstName} {ru.LastName}" : "",
                    ReportingManagerHRPosition = (ru != null && ru.DesignationId != null && designationDict.TryGetValue(ru.DesignationId.Value, out var title)) ? title : "",
                    NewOrExistingPosition = user.NewExternalPositionText,
                    PreviousUser = pu != null ? $"{pu.FirstName} {pu.LastName} [{pu.EmployeeCode}]" : "New",
                    LicenseType = user.LicenseTypeId > 0 && licenseDict.TryGetValue(user.LicenseTypeId.Value, out var license) ? license : "",
                    GroupValues = context.V_UserGroupEmailMappings.Where(x => x.UserId == user.Id && !x.IsDeleted).Select(x => x.MailId).ToList(),
                    CreatedDate = user.CreatedDate.ToString("dd-MM-yyyy")
                };

            }).ToList();

            // 🔹 Determine dynamic group count
            int maxGroupCount = exportList.Max(x => x.GroupValues.Count);

            var headers = new List<string> {
                "Status", "Employee Code", "Work Day ID", "Name", "Bussines Mail ID", "Mobile Number",
                "Department", "HR Position (Job Title)", "Gender", "Branch", "Location", "Region/Zone",
                "Reporting Manager", "Reporting Manager HR Position", "New/Existing Position",
                "Previous User", "License Type","Created Date"
            };
            for (int i = 1; i <= maxGroupCount; i++)
            {
                headers.Add($"Group {i}");
            }

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Users");

            // 🔹 Write headers
            for (int i = 0; i < headers.Count; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
                worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                worksheet.Cells[1, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // 🔹 Write data rows
            int row = 2;
            foreach (var item in exportList)
            {
                int col = 1;
                worksheet.Cells[row, col++].Value = item.Status;
                worksheet.Cells[row, col++].Value = item.EmployeeCode;
                worksheet.Cells[row, col++].Value = item.WorkdayId;
                worksheet.Cells[row, col++].Value = item.Name;
                worksheet.Cells[row, col++].Value = item.BussinesMailId;
                worksheet.Cells[row, col++].Value = item.MobileNumber;
                worksheet.Cells[row, col++].Value = item.Department;
                worksheet.Cells[row, col++].Value = item.HRPosition;
                worksheet.Cells[row, col++].Value = item.Gender;
                worksheet.Cells[row, col++].Value = item.Branch;
                worksheet.Cells[row, col++].Value = item.Location;
                worksheet.Cells[row, col++].Value = item.Region;
                worksheet.Cells[row, col++].Value = item.ReportingManager;
                worksheet.Cells[row, col++].Value = item.ReportingManagerHRPosition;
                worksheet.Cells[row, col++].Value = item.NewOrExistingPosition;
                worksheet.Cells[row, col++].Value = item.PreviousUser;
                worksheet.Cells[row, col++].Value = item.LicenseType;
                worksheet.Cells[row, col++].Value = item.CreatedDate;

                foreach (var g in item.GroupValues)
                {
                    worksheet.Cells[row, col++].Value = g;
                }

                row++;
            }

            // 🔹 AutoFit & Table Formatting
            if (worksheet.Dimension != null)
            {
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            }

            if (exportList.Any())
            {
                var tableRange = worksheet.Cells[1, 1, exportList.Count + 1, headers.Count];
                var table = worksheet.Tables.Add(tableRange, "UserExportTable");
                table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
                table.ShowFilter = true;
            }

            return package.GetAsByteArray();
        }

        private IQueryable<ViewAspNetUsersDto> BuildUserQuery(UserParams userParams, UserDetailDto user)
        {
            var query = _context.V_AspNetUsers

                 .Where(r => !r.IsDeleted && r.OrganizationId == _identityContext.OrganizationId && r.Id != 1 &&
                    (string.IsNullOrWhiteSpace(userParams.EmployeeCode) || r.EmployeeCode.Contains(userParams.EmployeeCode)) &&
                    (string.IsNullOrWhiteSpace(userParams.WorkdayId) || r.WorkdayId.ToString().Contains(userParams.WorkdayId)) &&
                    (string.IsNullOrWhiteSpace(userParams.FirstName) || r.FirstName.Contains(userParams.FirstName)) &&
                    (string.IsNullOrWhiteSpace(userParams.DepartmentName) || r.DepartmentName.Contains(userParams.DepartmentName)) &&
                    (string.IsNullOrWhiteSpace(userParams.BranchName) || r.BranchName.Contains(userParams.BranchName)) &&
                    (string.IsNullOrWhiteSpace(userParams.LocationName) || r.LocationName.Contains(userParams.LocationName)) &&
                    (string.IsNullOrWhiteSpace(userParams.PersonalEmail) || r.PersonalEmail.Contains(userParams.PersonalEmail)) &&
                    (string.IsNullOrWhiteSpace(userParams.PersonalPhoneNumber) || r.PersonalPhoneNumber.Contains(userParams.PersonalPhoneNumber)) &&
                    (string.IsNullOrWhiteSpace(userParams.Gender) || r.Gender.Contains(userParams.Gender)) &&
                    (string.IsNullOrWhiteSpace(userParams.NewExternalPositionText) || r.NewExternalPositionText.Contains(userParams.NewExternalPositionText)) &&
                    (string.IsNullOrWhiteSpace(userParams.DesignationName) || r.DesignationName.Contains(userParams.DesignationName)) &&
                    (string.IsNullOrWhiteSpace(userParams.FullName) || r.FullName.Contains(userParams.FullName)) &&
                    (string.IsNullOrWhiteSpace(userParams.UserName) || r.UserName.Contains(userParams.UserName))
                );

            return query;
        }

        public async Task<Response<object>> GetPreviouslyHeldByAsync(int OrgnizationId)
        {

            var result = await (
                                from user in _userManager.Users
                                join designation in _context.DesignationMasters
                                    on user.DesignationId equals designation.Id into desigGroup
                                from designation in desigGroup.DefaultIfEmpty()
                                where user.OrganizationId == Convert.ToInt32(OrgnizationId)
                                select new
                                {
                                    user.Id,
                                    user.FirstName,
                                    user.LastName,
                                    user.EmployeeCode,
                                    DesignationName = designation != null ? designation.Name : null
                                }
                            ).ToListAsync();

            // Now order by FirstName, LastName, and DesignationName
            var orderedResult = result
                .OrderBy(r => r.FirstName)
                .ThenBy(r => r.LastName)
                .ThenBy(r => r.DesignationName)
                .Select(r => new
                {
                    r.Id,
                    FirstName = $"{r.FirstName} {r.LastName} [{r.EmployeeCode}]",
                    r.DesignationName
                });

            var message = result.Count > 0 ? $"Found {result.Count} user(s)" : "No users found.";
            return new Response<object>(orderedResult, result.Count > 0, message);

        }

        public async Task<Response<CreateUserDto>> UpdateUserStatusAsync(int id, int userId)
        {
            // var designation = await _context.DesignationMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            var designation = _userManager.Users.Where(u => u.Id == id).FirstOrDefault();
            if (designation == null)
            {
                return new Response<CreateUserDto>(null, false, message: "No designation found.");
            }
            designation.IsActive = !designation.IsActive;
            designation.UpdatedBy = userId;
            designation.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var DesignationDto = new CreateUserDto
            {
                Id = designation.Id,
                // Name = designation.Name,
                IsActive = designation.IsActive,

            };
            return new Response<CreateUserDto>(DesignationDto, true, message: "designation status updated successfully.");
        }

        public async Task<Response<List<LocationDto>>> GetLocationByBranchIdAsync(int branchId)
        {
            var branchs = await _context.BranchLocationMappings
                        .Where(blm => blm.BranchId == Convert.ToInt32(branchId))
                        .Join(_context.LocationMasters,
                                  blm => blm.LocationId,
                                  bm => bm.Id,
                                  (blm, bm) => new LocationDto
                                  {
                                      Name = bm.Name,
                                      Id = bm.Id
                                  }).ToListAsync();
            var message = branchs.Count != 0 ? $"Number of branchs(s) found: {branchs.Count}" : "No branchs found.";
            return new Response<List<LocationDto>>(branchs, branchs.Count != 0, message: "No of Count found");
        }

        public async Task<Response<List<GroupLicenseTypeDto>>> GetGroupLicenseTypesAsync()
        {
            var licenseTypes = await (from b in _context.GroupLicenseTypes
                                      where b.IsActive
                                      select new GroupLicenseTypeDto
                                      {
                                          Id = b.Id,
                                          Name = b.Name
                                      }).ToListAsync();

            var message = licenseTypes.Count != 0 ? $"Number of licence(s) found: {licenseTypes.Count}" : "No licence found.";
            return new Response<List<GroupLicenseTypeDto>>(licenseTypes, licenseTypes.Count != 0, message: message);
        }

        public async Task<byte[]> ExportUserTemplate()
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("UserMaster");

            // Define column headers
            string[] headers = [
                "Employee Type","Workday ID", "Employee Code", "First Name", "Last Name",
                "Email Id", "Date of Joining","Phone No","Department","HR_Position","Gender","Branch","Location","Region","Reporting_To",
                "License_Type","User_Group","Employee_Role"
            ];

            // Set headers
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
            }

            // Apply header styles (bold text, white font, blue background, center alignment)
            using (var range = worksheet.Cells[1, 1, 1, headers.Length])
            {
                range.Style.Font.Bold = true;
                range.Style.Font.Color.SetColor(System.Drawing.Color.White);
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 112, 192));
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            }

            // Add two dummy rows
            string[][] dummyData =
                         {
                            [
                             "ON ROLL", "240098824", "8174", "Rahul", "Rai",
                             "rahul.rai@haierindia.com", "2023-01-15","8802660854","IT","Manager – Application Development","Male","Head Office","HO","North 2","Manoj Pahuja [7025]",
                             "E1","dsc@haierindia.com","User"
                            ],
                            [
                                 "OFF ROLL", "", "GI-3787430", "Ben", "Stoke",
                             "ben.stoke@ex.haierindia.com", "2021-04-08","8845887676","IT","Manager – Application Development","Male","Head Office","HO","North 2","Manoj Pahuja [7025]",
                             "E1","dsc@haierindia.com","User"
                            ]
                        };

            // Add dummy data rows
            for (int row = 0; row < dummyData.Length; row++)
            {
                for (int col = 0; col < dummyData[row].Length; col++)
                {
                    worksheet.Cells[row + 2, col + 1].Value = dummyData[row][col];
                }
            }


            //await  DataValidation(package.Workbook, worksheet);
            await DataValidationUserMulti(worksheet, package.Workbook);


            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Convert to byte array and return
            var stream = new MemoryStream();
            package.SaveAs(stream);
            stream.Position = 0;

            return package.GetAsByteArray();
        }

        private async Task DataValidationUserMulti(ExcelWorksheet worksheet, ExcelWorkbook workbook)
        {
            try
            {
                // Create or get the hidden worksheet for validation lists
                var listSheet = workbook.Worksheets.FirstOrDefault(ws => ws.Name == "Lists")
                           ?? workbook.Worksheets.Add("Lists");
                listSheet.Hidden = eWorkSheetHidden.VeryHidden;
                listSheet.Cells.Clear();

                int currentListColumn = 1;
                int dynamicRange = 2000;

                // ---- Asset Names (Column E) ----
                await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.BranchMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Branch",
                        $"L2:L{dynamicRange}",
                        currentListColumn++);

                await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.LocationMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Location",
                        $"M2:M{dynamicRange}",
                        currentListColumn++);

                await ExcelWorksheetUtility.AddDropdownFromDb(
                       _context.RegionMasters.Where(a => !a.IsDeleted),
                       a => a.Name.Trim(),
                       listSheet,
                       worksheet,
                       "Region",
                       $"N2:N{dynamicRange}",
                       currentListColumn++);

                await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.DepartmentMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Department",
                        $"I2:I{dynamicRange}",
                        currentListColumn++);

                await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.DesignationMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "HR_Position",
                        $"J2:J{dynamicRange}",
                        currentListColumn++);

                ExcelWorksheetUtility.AddDropdownList(
                        listSheet,
                        worksheet,
                        "Gender",
                        new List<string> { "Male", "Female" },
                        $"K2:K{dynamicRange}",         // target cells
                        currentListColumn++
                    );


                await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.Users.Where(a => !a.IsDeleted),
                        a => a.FirstName + " " + a.LastName.Trim() + " [" + a.EmployeeCode + "]",
                        listSheet,
                        worksheet,
                        "Reporting_To",
                        $"O2:O{dynamicRange}",
                        currentListColumn++);

                await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.GroupLicenseTypes,
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "License_Type",
                        $"P2:P{dynamicRange}",
                        currentListColumn++);

                await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.UserGroupDirectories,
                        a => a.GroupName.Trim(),
                        listSheet,
                        worksheet,
                        "User_Group",
                        $"Q2:Q{dynamicRange}",
                        currentListColumn++);


            }
            catch (Exception ex)
            {

            }
        }

        public async Task<Response<object>> ValidateUserExcelAndDumpAsync(Stream fileStream, string userId)
        {
            if (fileStream == null || fileStream.Length == 0)
                return new Response<object>(null, false, "Invalid file stream.");

            var user = await _utilityService.GetUserByIdAsync(userId).ConfigureAwait(false);
            if (user == null)
                return new Response<object>(null, false, "User not found.");

            var assetData = ExcelHelper.ConvertExcelToDataTable(fileStream);
            if (assetData == null || assetData.Rows.Count == 0)
                return new Response<object>(null, false, "No data found in the uploaded file.");

            var requiredColumns = new Dictionary<string, Type>
    {
        { "CreatedBy", typeof(int) },
        { "OrganizationId", typeof(int) },
        { "DepartmentId", typeof(int) }
    };
            _bulkInsertUtility.AddMissingColumns(assetData, requiredColumns);

            if (!int.TryParse(userId, out var createdBy)) createdBy = 0;

            foreach (DataRow row in assetData.Rows)
            {
                row["CreatedBy"] = createdBy;
                row["OrganizationId"] = user.OrganizationId;
                row["DepartmentId"] = user.DepartmentId;
            }

            ExcelHelper.NormalizeColumnNames(assetData);

            var (rowsInserted, requestId) = await _bulkInsertUtility
                .Bulk_UserInsertAsync(assetData, "UserMasterImports", batchSize: 10000)
                .ConfigureAwait(false);

            if (rowsInserted == 0)
                return new Response<object>(null, false, "Bulk insert failed. No records were inserted.");

            var invalidEntries = await CheckInvalidUserAsync(requestId.ToString()).ConfigureAwait(false);

            if (invalidEntries.Any())
            {
                return new Response<object>(
                    new { RequestId = requestId, InvalidEntries = invalidEntries },
                    false,
                    $"Imported {rowsInserted} records with issues. Some values do not match master data."
                );
            }

            return new Response<object>(
                new { RequestId = requestId },
                true,
                $"{rowsInserted} records imported successfully. Request ID: {requestId}"
            );
        }

        public async Task<List<InvalidAssetEntryDto>> CheckInvalidUserAsync(string requestNumber)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RequestNumber", requestNumber, DbType.String);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var result = await connection.QueryAsync<InvalidAssetEntryDto>(
                "SP_CheckInvalidUserEntries",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            return result.ToList();
        }

        public async Task<Response<string>> ImportUserDataAsync(string requestNumber, bool updateSapAdminCode, string userId)
        {

            var user = await _utilityService.GetUserByIdAsync(userId).ConfigureAwait(false);
            if (user == null)
                return new Response<string>(null, false, "User not found.");


            // Populate required columns
            int createdBy = int.TryParse(userId, out var parsedUserId) ? parsedUserId : 0;

            // Execute stored procedure for further processing
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RequestNumber", requestNumber, DbType.String);
            queryParameters.Add("@OrganizationId", user.OrganizationId, DbType.Int32);
            queryParameters.Add("@CreatedBy", createdBy, DbType.Int32);
            // queryParameters.Add("@updateSapAdminCode", updateSapAdminCode, DbType.Boolean);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);
            await connection.ExecuteAsync("SP_ImportUserData", queryParameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);

            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");
            return new Response<string>(null, status == 1, message);

        }

        public async Task<List<DepartmentDTO>> GetDepartmentList(int id)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", id, DbType.Int32);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var result = await connection.QueryAsync<DepartmentDTO>(
                "SP_GetDepartmentList",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            return result.ToList();
        }

        public async Task<Response<bool>> MapDepartmentsAsync(MapDepartmentRequest request)
        {

            if (request.DepartmentIds == null || !request.DepartmentIds.Any())
            {
                return Response<bool>.Fail("Please select at least one department");
            }

            using var con = new SqlConnection(
                _config.GetConnectionString("DefaultConnection")
            );

            var table = new DataTable();
            table.Columns.Add("DepartmentId", typeof(int));

            foreach (var id in request.DepartmentIds)
                table.Rows.Add(id);

            var param = new DynamicParameters();
            param.Add("@UserId", request.UserId);
            param.Add("@DepartmentIds",
                table.AsTableValuedParameter("dbo.DepartmentIdTable"));
            param.Add("@IsSuccess",
                dbType: DbType.Boolean,
                direction: ParameterDirection.Output);
            param.Add("@Message",
                dbType: DbType.String,
                size: 200,
                direction: ParameterDirection.Output);

            await con.ExecuteAsync(
                "dbo.SP_DepartmentMap",
                param,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = param.Get<bool>("@IsSuccess");
            string message = param.Get<string>("@Message");

            if (!isSuccess)
                return Response<bool>.Fail(message);

            return Response<bool>.Success(true, message);
        }


        #region SBU Mapping
        public async Task<List<DepartmentDTO>> GetSBUDepartmentsByUserAsync(int userId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", userId, DbType.Int32);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var result = await connection.QueryAsync<DepartmentDTO>(
                "SP_GetSBUDepartmentsByUserMapping",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            return [.. result];
        }

        public async Task<Response<bool>> SaveSBUDepartmentsByUserAsync(UserSbuDepartmentMappingDto request)
        {
            if (request.DepartmentIds == null || !request.DepartmentIds.Any())
            {
                return Response<bool>.Fail("Please select at least one department");
            }

            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var table = new DataTable();
            table.Columns.Add("DepartmentId", typeof(int));

            foreach (var id in request.DepartmentIds)
                table.Rows.Add(id);

            var param = new DynamicParameters();
            param.Add("@UserId", request.UserId);
            param.Add("@DepartmentIds", table.AsTableValuedParameter("dbo.DepartmentIdTable")); // Adjust table type name if needed
            param.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            param.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            // TODO: Ensure your SQL database has this Stored Procedure ("SP_SaveSBUDepartmentsByUserMapping")
            await con.ExecuteAsync(
                "dbo.SP_SaveSBUDepartmentsByUserMapping", 
                param,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = param.Get<bool>("@IsSuccess");
            string message = param.Get<string>("@Message");

            if (!isSuccess)
                return Response<bool>.Fail(message);

            return Response<bool>.Success(true, message);
        }

        #endregion


        #region BM Mapping
        public async Task<List<BMBranchMappingDto>> GetBMBranchByUserAsync(int userId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", userId, DbType.Int32);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var result = await connection.QueryAsync<BMBranchMappingDto>(
                "SP_GetBMBranchByUserMapping",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            return [.. result];
        }

        public async Task<Response<bool>> SaveBMBranchByUserAsync(UserBcmBranchMappingDto request)
        {
            if (request.BranchIds == null || !request.BranchIds.Any())
            {
                return Response<bool>.Fail("Please select at least one branch");
            }

            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var table = new DataTable();
            table.Columns.Add("BranchId", typeof(int));

            foreach (var id in request.BranchIds)
                table.Rows.Add(id);

            var param = new DynamicParameters();
            param.Add("@UserId", request.UserId);
            param.Add("@BranchIds", table.AsTableValuedParameter("dbo.BranchIdTable")); // Adjust table type name if needed
            param.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            param.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            // TODO: Ensure your SQL database has this Stored Procedure ("SP_SaveBCMBranchByUserMapping")
            await con.ExecuteAsync(
                "dbo.SP_SaveBMBranchByUserMapping", 
                param,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = param.Get<bool>("@IsSuccess");
            string message = param.Get<string>("@Message");

            if (!isSuccess)
                return Response<bool>.Fail(message);

            return Response<bool>.Success(true, message);
        }

        #endregion

        #region BCM Mapping
        public async Task<List<BCMLocationMappingDto>> GetBCMLocationByUserAsync(int userId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", userId, DbType.Int32);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var result = await connection.QueryAsync<BCMLocationMappingDto>(
                "SP_GetBCMLocationByUserMapping",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            return [.. result];
        }

        public async Task<Response<bool>> SaveBCMLocationByUserAsync(UserBcmLocationMappingDto request)
        {
            if (request.LocationIds == null || !request.LocationIds.Any())
            {
                return Response<bool>.Fail("Please select at least one location");
            }

            using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var table = new DataTable();
            table.Columns.Add("LocationId", typeof(int));

            foreach (var id in request.LocationIds)
                table.Rows.Add(id);

            var param = new DynamicParameters();
            param.Add("@UserId", request.UserId);
            param.Add("@LocationIds", table.AsTableValuedParameter("dbo.LocationIdTable")); // Adjust table type name if needed
            param.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            param.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            await con.ExecuteAsync(
                "dbo.SP_SaveBCMLocationByUserMapping", 
                param,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = param.Get<bool>("@IsSuccess");
            string message = param.Get<string>("@Message");

            if (!isSuccess)
                return Response<bool>.Fail(message);

            return Response<bool>.Success(true, message);
        }

        #endregion
    }
}
