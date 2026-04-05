using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.GatePassDto;
using AMS.Model.Entities.Views.Asset;
using AMS.Model.Enums;
using AMS.Model.Pagging;
using AMS.Service.Repository;
using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Helper.Excel
{
    public  class GatePassExportHelper(ApplicationDbContext context, IMapper mapper, UtilityService utilityService, IdentityContextDto identityContext)
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IdentityContextDto _identityContext = identityContext;

        public IQueryable<GatePassDetailsDto> BuildFilteredGatePassQuery(GatePassListParam gatepassParams,UserDetailDto user)
        {
            var query = _context.VW_GatePassSummary
                .Select(v => new GatePassDetailsDto
                {
                    GatePassId = v.GatePassId,
                    GatePassNumber = v.GatePassNumber,
                    Model = v.Model,
                    PurchaseDate = v.PurchaseDate,
                    VendorName = v.VendorName,
                    VendorAddress = v.VendorAddress,
                    Remark = v.Remark,
                    Through = v.Through,
                    Purpose = v.Purpose,
                    PickupBy = v.PickupBy,
                    PickupContactNo = v.PickupContactNo,
                    FromlocationName = v.FromlocationName,
                    TolocationName = v.TolocationName,
                    ReturnableDate = v.ReturnableDate,
                    FromlocationId=v.FromlocationId,
                    TolocationId=v.TolocationId,
                    CurrentStatus = v.CurrentStatus,
                    CreatedDate = v.CreatedDate,

                    Assets = string.IsNullOrEmpty(v.AssetsJson)
                        ? new List<GatePassAssetDto>()
                        : JsonConvert.DeserializeObject<List<GatePassAssetDto>>(v.AssetsJson),

                    Approvals = string.IsNullOrEmpty(v.ApprovalsJson)
                        ? new List<GatePassApprovalDto>()
                        : JsonConvert.DeserializeObject<List<GatePassApprovalDto>>(v.ApprovalsJson)
                })
                .Where(r => string.IsNullOrWhiteSpace(gatepassParams.GatePassNumber)
                                || r.GatePassNumber.Contains(gatepassParams.GatePassNumber))
                .Where(r => string.IsNullOrWhiteSpace(gatepassParams.Model)
                                || r.Model.Contains(gatepassParams.Model))
                .Where(r => string.IsNullOrWhiteSpace(gatepassParams.VendorName)
                                || r.VendorName.Contains(gatepassParams.VendorName))
                .Where(r => string.IsNullOrWhiteSpace(gatepassParams.VendorAddress)
                                || r.VendorAddress.Contains(gatepassParams.VendorAddress))
                .Where(r => string.IsNullOrWhiteSpace(gatepassParams.Remark)
                                || r.Remark.Contains(gatepassParams.Remark))
                .Where(r => string.IsNullOrWhiteSpace(gatepassParams.Purpose)
                                || r.Purpose.Contains(gatepassParams.Purpose))
                .Where(r => string.IsNullOrWhiteSpace(gatepassParams.Through)
                                || r.Through.Contains(gatepassParams.Through))
                .Where(r => string.IsNullOrWhiteSpace(gatepassParams.PickupBy)
                                || r.PickupBy.Contains(gatepassParams.PickupBy))
                 .Where(r => gatepassParams.PickupContactNo == 0
                || r.PickupContactNo.ToString().Contains(gatepassParams.PickupContactNo.ToString()))
                 .Where(r => string.IsNullOrWhiteSpace(gatepassParams.FromlocationName)
                                || r.FromlocationName.Contains(gatepassParams.FromlocationName))
                 .Where(r => string.IsNullOrWhiteSpace(gatepassParams.TolocationName)
                                || r.TolocationName.Contains(gatepassParams.TolocationName))
                  .Where(r => !gatepassParams.ReturnableDate.HasValue || (r.ReturnableDate.HasValue &&
                r.ReturnableDate.Value.Date == gatepassParams.ReturnableDate.Value.Date))

                .Where(r => string.IsNullOrWhiteSpace(gatepassParams.CurrentStatus)
                                || r.CurrentStatus == gatepassParams.CurrentStatus)
                .Where(r => !gatepassParams.PurchaseDate.HasValue || (r.PurchaseDate.HasValue &&
                r.PurchaseDate.Value.Date == gatepassParams.PurchaseDate.Value.Date))
                
                .Where(r => !gatepassParams.CreatedDate.HasValue || (r.CreatedDate.HasValue &&
                r.CreatedDate.Value.Date == gatepassParams.CreatedDate.Value.Date));

                //.Where(r => string.IsNullOrWhiteSpace(gatepassParams.EmployeeName)
                //                || r.EmployeeName.Contains(gatepassParams.EmployeeName))
                //.Where(r => string.IsNullOrWhiteSpace(gatepassParams.EmployeeCode)
                //                || r.EmployeeCode.Contains(gatepassParams.EmployeeCode))
                //.Where(r => string.IsNullOrWhiteSpace(gatepassParams.WorkdayId)
                //                || r.WorkdayId.Contains(gatepassParams.WorkdayId));

            return query;
        }



        #region Role-Based Filters

        private IQueryable<ViewAssetInventory> ApplyRoleBasedFilters(IQueryable<ViewAssetInventory> query)
        {
            if (query == null) throw new ArgumentNullException(nameof(query));

            var user = _utilityService.GetUserById(_identityContext.UserId.ToString());
            if (user == null) throw new InvalidOperationException("User not found.");

            // Organization filter
            if (!IsSystemAdmin(user))
            {
                query = query.Where(record => record.OrganizationId == user.OrganizationId);
            }

            // Department filter
            if (!HasAnyAdminRole(user))
            {
                query = query.Where(record => record.DepartmentId == user.DepartmentId);
            }

            // Logistics filter
            if (IsLogisticsUser(user))
            {
                query = query.Where(record => record.DepartmentId == _identityContext.DepartmentId);
            }

            // BLM filter
            if (IsBLM(user))
            {
                var warehouseId = GetUserWarehouseId();
                if (warehouseId != default)
                {
                    query = query.Where(record => record.WarehouseId == warehouseId);
                }
            }

            return query;
        }

        private bool IsSystemAdmin(UserDetailDto user) =>
            user.Roles.Contains(RoleNames.SystemAdministrator.ToString());

        private bool HasAnyAdminRole(UserDetailDto user) =>
            user.Roles.Contains(RoleNames.Admin.ToString()) ||
            user.Roles.Contains(RoleNames.SuperAdmin.ToString()) ||
            user.Roles.Contains(RoleNames.ProtectedUser.ToString());

        private bool IsLogisticsUser(UserDetailDto user)
        {
            var departmentName = _context.V_AspNetUsers
                .Where(u => u.Id == _identityContext.UserId)
                .Select(u => u.DepartmentName)
                .FirstOrDefault();

            return departmentName == DepartmentNames.Logistics;
        }

        private bool IsBLM(UserDetailDto user) =>
            user.Roles.Contains(RoleNames.BLM.ToString());

        private int GetUserWarehouseId() =>
            _context.UserWarehouseMappings
                .Where(w => w.UserId == _identityContext.UserId)
                .Select(w => w.WarehouseId)
                .FirstOrDefault();

        private static class DepartmentNames
        {
            public const string Logistics = "Logistics";
        }

        #endregion
    }
}
