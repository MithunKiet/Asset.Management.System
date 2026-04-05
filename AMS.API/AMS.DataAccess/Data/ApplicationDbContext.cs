using AMS.Model.Dto.GatePassDto;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Dto.ViewDto.GatePassView;
using AMS.Model.Dto.ViewDto.PurchaseOrderView;
using AMS.Model.Entities;
using AMS.Model.Entities.Accessories;
using AMS.Model.Entities.AssetVerification;
using AMS.Model.Entities.Assets;
using AMS.Model.Entities.IdentityTables;
using AMS.Model.Entities.InternalPurchaseRequests;
using AMS.Model.Entities.Logistics.Amortization;
using AMS.Model.Entities.Logistics.Disposal;
using AMS.Model.Entities.Logistics.RepairMaintenance;
using AMS.Model.Entities.Logistics.TransferAsset;
using AMS.Model.Entities.Mapping;
using AMS.Model.Entities.Masters;
using AMS.Model.Entities.PurchaseOrder;
using AMS.Model.Entities.RaiesRequest;
using AMS.Model.Entities.SoftwareInventory;
using AMS.Model.Entities.Views;
using AMS.Model.Entities.Views.Accessories;
using AMS.Model.Entities.Views.Asset;
using AMS.Model.Entities.Views.Logistics;
using AMS.Model.Entities.Views.Logistics.Disposal;
using AMS.Model.Entities.Views.Logistics.RepairMaintenance;
using AMS.Model.Entities.Views.Logistics.TransferAsset;
using AMS.Model.Entities.Views.RaiesRequest;
using AMS.Model.Entities.Views.Transaction;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace AMS.DataAccess.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser, AppRole, int, IdentityUserClaim<int>,
      AppUserRole, IdentityUserLogin<int>, IdentityRoleClaim<int>, IdentityUserToken<int>>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        #region entities

        public DbSet<AppSetting> AppSettings { get; set; }
        public DbSet<LoginHistory> LoginHistories { get; set; }
        public DbSet<UserPasswordHistory> UserPasswordHistory { get; set; }
        public DbSet<OrganizationMaster> OrganizationMasters { get; set; }
        public DbSet<DivisionMaster> DivisionMasters { get; set; }
        public DbSet<RegionMaster> RegionMasters { get; set; }
        public DbSet<StateMaster> StateMasters { get; set; }
        public DbSet<BranchMaster> BranchMasters { get; set; }
        public DbSet<DepartmentMaster> DepartmentMasters { get; set; }
        public DbSet<DesignationMaster> DesignationMasters { get; set; }
        public DbSet<CategoryMaster> CategoryMasters { get; set; }
        public DbSet<SubCategoryMaster> SubCategoryMasters { get; set; }
        public DbSet<BrandMaster> BrandMasters { get; set; }
        public DbSet<AssetMaster> AssetMasters { get; set; }
        public DbSet<AssetDescription> AssetNameVariations { get; set; }
        public DbSet<TypeMaster> TypeMasters { get; set; }
        public DbSet<AssetBrandMapping> AssetBrandMapping { get; set; }
        public DbSet<ModelMaster> ModelMasters { get; set; }
        public DbSet<LocationMaster> LocationMasters { get; set; }
        public DbSet<AssetCategoryMaster> AssetCategoryMasters { get; set; }
        public DbSet<OwnershipMaster> OwnershipMasters { get; set; }

        public DbSet<MenuMaster> MenuMasters { get; set; }
        public DbSet<SubMenuMaster> SubMenuMasters { get; set; }

        public DbSet<AssetInventory> AssetInventories { get; set; }

        public DbSet<AssetInventoryImport> AssetInventoryImports { get; set; }
        public DbSet<AssetConfiguration> AssetConfigurations { get; set; }
        public DbSet<ViewHardwareSpecification> ViewHardwareSpecifications { get; set; }
        public DbSet<DesignationDepartmentMapping> DesignationDepartmentMappings { get; set; }
        public DbSet<VendorMaster> VendorMasters { get; set; }
        public DbSet<AccessoryMaster> AccessoryMasters { get; set; }
        public DbSet<StockCategory> StockCategories { get; set; }
        public DbSet<ConditionMaster> ConditionMasters { get; set; }
        public DbSet<AssetStatusMaster> AssetStatus { get; set; }


        public DbSet<AccessoryInventoryHeader> AccessoryInventoryHeaders { get; set; }
        public DbSet<AccessoryInventoryDetail> AccessoryInventoryDetails { get; set; }
        public DbSet<AgeMaster> AgeMasters { get; set; }
        public DbSet<JustificationCriteriaMaster> JustificationCriteriaMasters { get; set; }

        public DbSet<SoftwareMasters> SoftwareMasters { get; set; }

        public DbSet<LicenseInventory> SoftwareInventories { get; set; }
        public DbSet<LicenceType> LicenceTypes { get; set; }
        public DbSet<GroupLicenseType> GroupLicenseTypes { get; set; }
        public DbSet<UserGroupDirectory> UserGroupDirectories { get; set; }
        public DbSet<TransactionType> TransactionTypes { get; set; }
        public DbSet<StatusMaster> StatusMasters { get; set; }

        public DbSet<PurchaseOrderTypeMaster> PurchaseOrderTypes { get; set; }
        public DbSet<PurchaseOrderHeaders> PurchaseOrderHeaders { get; set; }
        public DbSet<PurchaseOrderDetails> PurchaseOrderDetails { get; set; }
        public DbSet<PurchaseOrderTermAndConditions> PurchaseOrderTermAndConditions { get; set; }
        public DbSet<PurchaseOrderScopeOfWork> PurchaseOrderScopeOfWork { get; set; }
        public DbSet<GatePassHeaderDto> GatePassHeaders { get; set; }
        public DbSet<GatePassDetailsDto> GatePassDetails { get; set; }

        public DbSet<WareHouseMaster> WareHouseMasters { get; set; }
        public DbSet<WarehouseInfrastructureMaster> WarehouseInfrastructureMasters { get; set; }
        public DbSet<RaiesRequestHeader> RaiesRequestHeaders { get; set; }
        public DbSet<ServiceProvider> ServiceProviders { get; set; }
        public DbSet<ConnectionType> ConnectionTypes { get; set; }



        public DbSet<AcquisitionTypeMaster> AcquisitionTypeMasters { get; set; }
        public DbSet<ProblemMaster> ProblemMasters { get; set; }
        public DbSet<AssetRepairMaintenanceRequest> AssetRepairMaintenanceRequest { get; set; }
        public DbSet<AssetRepairMaintenanceItem> AssetRepairMaintenanceItem { get; set; }
        public DbSet<TransferDetail> TransferDetails { get; set; }
        public DbSet<AssetDisposalDocument> AssetDisposalDocuments { get; set; }
        public DbSet<AssetDisposalFIAcknowledgeDocument> AssetDisposalFIAcknowledgeDocuments { get; set; }
        public DbSet<AssetDisposalQuotationDocument> AssetDisposalQuotationDocuments { get; set; }
        public DbSet<AssetDisposalRequestHeader> AssetDisposalRequestHeaders { get; set; }
        public DbSet<AssetDisposalRequestDetail> AssetDisposalRequestDetails { get; set; }
        public DbSet<AssetAmortizationQuotationDocument> AssetAmortizationQuotationDocuments { get; set; }
        public DbSet<AssetAmortizationPurchaseOrderDocument> AssetAmortizationPurchaseOrderDocuments { get; set; }
        public DbSet<AssetAmortizationInstallment> AssetAmortizationInstallments { get; set; }
        public DbSet<VerificationCycle> VerificationCycles { get; set; }
        public DbSet<VerificationCyclesDetail> VerificationCyclesDetails { get; set; }
        public DbSet<AssetAssignment> AssetAssignments { get; set; }
        public DbSet<AssetVerificationRecord> AssetVerifications { get; set; }
        public DbSet<ApprovalLog> ApprovalLogs { get; set; }
        public DbSet<VerificationNotification> VerificationNotifications { get; set; }

        #endregion

        #region Mapping entities
        public DbSet<OrganizationDepartmentMapping> OrganizationDepartmentMappings { get; set; }
        public DbSet<BranchLocationMapping> BranchLocationMappings { get; set; }
        public DbSet<UserDepartmentMapping> UserDepartmentMappings { get; set; }
        public DbSet<SBUDepartmentMapping> SBUDepartmentMappings { get; set; }
        public DbSet<OrganizationDepartmentAccessoryMapping> OrganizationDepartmentAccessoryMappings { get; set; }
        public DbSet<ViewAccessoryOrgDeptMapping> V_AccessoryOrgDeptMapping { get; set; }
        public DbSet<OrganizationAssetMapping> OrganizationAssetMappings { get; set; }
        public DbSet<UserGroupEmailMapping> UserGroupEmailMappings { get; set; }
        public DbSet<MenuAccessMapping> MenuAccessMappings { get; set; }
        public DbSet<UserWarehouseMapping> UserWarehouseMappings { get; set; }
        public DbSet<DepartmentLocationMapping> DepartmentLocationMappings { get; set; }
        public DbSet<VendorDepartmentMapping> VendorDepartmentMappings { get; set; }

        #endregion

        #region views
        public DbSet<ViewAssetInventory> V_AssetInventories { get; set; }
        public DbSet<AssetProcurementDetailView> V_AssetProcurementDetails { get; set; }
        public DbSet<AssetProcurementYearlySummaryView> V_AssetProcurementYearlySummary { get; set; }
        public DbSet<ViewAssetInventoriesMaster> V_AssetInventoriesMaster { get; set; }
        public DbSet<AccessoryInventoryHeaderView> V_AccessoryInventoryHeaders { get; set; }
        public DbSet<AccessoryInventoryDetailView> V_AccessoryInventoryDetails { get; set; }
        public DbSet<AccessoryMasterRequestableDto> V_AccessoryMasterRequestable { get; set; }
        public DbSet<AccessoryInventoryDetailExtendedView> V_AccessoryInventoryDetailExtended { get; set; }
        public DbSet<ViewAspNetUsersDto> V_AspNetUsers { get; set; }
        public DbSet<ViewAspNetUserRoleDto> V_AspNetUserRoles { get; set; }
        public DbSet<ViewSoftwareInventoriesDto> V_SoftwareInventory { get; set; }
        public DbSet<V_UserLicenseTransactions> V_UserLicenseTransactions { get; set; }
        public DbSet<ViewPurchaseOrderDto> V_UserPurchaseOrder { get; set; }
        public DbSet<ViewUserAssetTransaction> V_UserAssetTransactions { get; set; }
        public DbSet<UserAccessoryTransactionView> V_UserAccessoryTransactions { get; set; }
        public DbSet<ViewRaiseRequestHeader> V_RaiesRequestHeaders { get; set; }
        public DbSet<ViewRaiseRequestDetail> V_RaiesRequestDetails { get; set; }
        public DbSet<ViewDesignationDepartment> V_DepartmentDesignationMapping { get; set; }
        public DbSet<ViewDatacardInventory> V_DatacardInventories { get; set; }
        public DbSet<ViewGatePassDto> V_GatePass { get; set; }
        public DbSet<ViewWareHouseMaster> V_WareHouseMasters { get; set; }
        public DbSet<UserGroupEmailMappingDto> V_UserGroupEmailMappings { get; set; }
        public DbSet<UserWarehouseMappingViewDto> V_UserWarehouseMappings { get; set; }
        public DbSet<AssetInventoryVerificationSummaryDto> V_AssetInventoryVerificationSummary { get; set; }
        public DbSet<AssetRepairMaintenanceItemView> V_AssetRepairMaintenanceItem { get; set; }
        public DbSet<TransferDetailsView> V_TransferDetails { get; set; }
        public DbSet<WarehouseInfrastructureMasterView> V_WarehouseInfrastructureMasterView { get; set; }
        public DbSet<WarehouseInfrastructureSummaryView> V_WarehouseInfrastructureSummaryView { get; set; }
        public DbSet<AssetDisposalRequestDetailView> V_AssetDisposalRequestDetails { get; set; }
        public DbSet<AssetDisposalRequestHeaderView> V_AssetDisposalRequestHeaders { get; set; }
        public DbSet<AssetDisposalEmailRecipientView> V_AssetDisposalEmailRecipients { get; set; }
        public DbSet<AssetAmortizationRequestHeaderView> V_AssetAmortizationRequestHeaders { get; set; }
        public DbSet<AssetAmortizationRequestDetailView> V_AssetAmortizationRequestDetails { get; set; }
        public DbSet<VW_GatePassSummary> VW_GatePassSummary { get; set; }
        public DbSet<GatePassApprovals> GatePassApprovals { get; set; }


        #endregion

        #region Internal Purchase 
        public DbSet<SupplierTypeMaster> SupplierTypeMasters { get; set; }

        #endregion


        #region
        public DbSet<AssetDepreciationDetailDto> AssetDepreciationDetails { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
