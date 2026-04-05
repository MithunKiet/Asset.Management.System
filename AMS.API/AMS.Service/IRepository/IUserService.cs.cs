using AMS.Model.Dto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace AMS.Service.IRepository
{
    public interface IUserService
    {
        Task<Response<object>> CreateUserAsync(CreateUserDto createUserDto, int createdBy);
        Task<Response<object>> SeedUserAsync(int createdBy);

        Task<Response<List<BranchDto>>> GetBranchByLocationIdAsync(int locationId);

        Task<Response<List<LocationDto>>> GetLocationByBranchIdAsync(int branchId);
        Task<Response<List<RegionDto>>> GetRegionByBranchIdAsync(int branchId);

        Task<Response<List<DepartmentDto>>> GetDepartmentAsync();

        Task<Response<List<DesignationDto>>> GetDesignationByDepartmentIdAsync(int departmentId);

        Task<Response<List<CreateUserDto>>> GetReportingToAsync(int departmentId);

        Task<Response<object>> GetPreviouslyHeldByAsync(int OrgnizationId);

        Task<Response<int>> GetEmployeeCodeAsync();
        Task<Response<object>> GenerateNewEmployeeCodeAsync();

        Task<PagedList<ViewAspNetUsersDto>> RetrievePaginatedUserasAsync(UserParams userParams);
        Task<Response<List<SearchUserDto>>> SearchOrganizationUsersAsync(string query, int maxResults = 50, CancellationToken cancellationToken = default);
        Task<Response<List<SearchUserDto>>> GetOrganizationUserByExactMatchAsync(string searchTxt, int maxResults = 50, CancellationToken cancellationToken = default);

        Task<Response<List<SearchUserDto>>> SearchOrganizationActiveUsersAsync(string query, int maxResults = 50, CancellationToken cancellationToken = default);

        Task<Response<CreateUserDto>> DeleteUserAsync(int id, int userId);

        Task<byte[]> ExcelExportAsync(UserParams userParams, string userId);

        Task<Response<CreateUserDto>> UpdateUserStatusAsync(int id, int userId);

        Task<Response<List<GroupLicenseTypeDto>>> GetGroupLicenseTypesAsync();

        Task<byte[]> ExportUserTemplate();

        Task<Response<object>> ValidateUserExcelAndDumpAsync(Stream fileStream, string userId);

        Task<Response<string>> ImportUserDataAsync(string requestNumber, bool updateSapAdminCode, string userId);

        Task<List<DepartmentDTO>> GetDepartmentList(int id);

        Task<Response<bool>> MapDepartmentsAsync(MapDepartmentRequest request);



        #region SBU Mapping
        Task<List<DepartmentDTO>> GetSBUDepartmentsByUserAsync(int userId);
        Task<Response<bool>> SaveSBUDepartmentsByUserAsync(AMS.Model.Dto.MappingDto.UserSbuDepartmentMappingDto request);
        #endregion

        #region BM Mapping
        Task<List<BMBranchMappingDto>> GetBMBranchByUserAsync(int userId);
        Task<Response<bool>> SaveBMBranchByUserAsync(AMS.Model.Dto.MappingDto.UserBcmBranchMappingDto request);
        #endregion

        #region BCM Mapping
        Task<List<BCMLocationMappingDto>> GetBCMLocationByUserAsync(int userId);
        Task<Response<bool>> SaveBCMLocationByUserAsync(AMS.Model.Dto.MappingDto.UserBcmLocationMappingDto request);
        #endregion


    }
}
