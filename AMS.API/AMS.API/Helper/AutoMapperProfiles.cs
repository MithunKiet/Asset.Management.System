using AMS.Model.Dto;
using AMS.Model.Dto.Exports;
using AMS.Model.Dto.Logistics;
using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.Request.Asset.logistics;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.Accessory;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Dto.ViewDto.RaiesRequest;
using AMS.Model.Entities.Assets;
using AMS.Model.Entities.IdentityTables;
using AMS.Model.Entities.Logistics.Amortization;
using AMS.Model.Entities.Masters;
using AMS.Model.Entities.Views;
using AMS.Model.Entities.Views.Accessories;
using AMS.Model.Entities.Views.Asset;
using AMS.Model.Entities.Views.Logistics;
using AMS.Model.Entities.Views.Logistics.Disposal;
using AMS.Model.Entities.Views.Logistics.RepairMaintenance;
using AMS.Model.Entities.Views.Logistics.TransferAsset;
using AMS.Model.Entities.Views.RaiesRequest;
using AutoMapper;


namespace AMS.API.Helper
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<OrganizationMasterDto, OrganizationMaster>().ReverseMap();
            CreateMap<RegionMasterDto, RegionMaster>().ReverseMap();
            CreateMap<StateMasterDto, StateMaster>().ReverseMap();
            CreateMap<BrandMasterDto, BranchMaster>().ReverseMap();
            CreateMap<ViewAssetInventoryDto, ViewAssetInventory>().ReverseMap();
            CreateMap<ExcelAssetInventoryDto, ViewAssetInventory>().ReverseMap();
            CreateMap<ExcelAssetInventoryLogisticDto, ViewAssetInventory>().ReverseMap();

            CreateMap<OwnershipDto, OwnershipMaster>().ReverseMap();
            CreateMap<AppSettingDto, AppSetting>().ReverseMap();
            CreateMap<SearchUserDto, AppUser>().ReverseMap();
            CreateMap<VendorMasterDto, VendorMaster>().ReverseMap();
            CreateMap<AccessoryInventoryDetailExtendedDto, AccessoryInventoryDetailExtendedView>().ReverseMap();
            CreateMap<ExcelAccessorytInventoryDto, AccessoryInventoryDetailExtendedDto>().ReverseMap();
            CreateMap<RaiesRequestHeaderDto, ViewRaiseRequestHeader>().ReverseMap();

            CreateMap<AssetConfigurationRequestDto, AssetConfiguration>().ReverseMap();
            CreateMap<ViewWareHouseDto, ViewWareHouseMaster>().ReverseMap();
            CreateMap<WarehouseInfrastructureMasterDto, WarehouseInfrastructureMasterView>().ReverseMap();
            CreateMap<WarehouseInfrastructureSummaryDto, WarehouseInfrastructureSummaryView>().ReverseMap();


            CreateMap<ViewRaiesRequestDetailDto, ViewRaiseRequestDetail>().ReverseMap();
            CreateMap<ViewDatacardInventory, ViewDatacardInventoryDto>().ReverseMap();
            CreateMap<ViewSoftwareInventoriesDto, ViewSoftwareInventoriesDto>().ReverseMap();
            CreateMap<ViewDatacardInventory, ExcelDatacardInventoryDto>();

            CreateMap<AssetInventoryVerificationSummaryDto, AssetInventoryVerificationSummaryDto>();

            CreateMap<ViewSoftwareInventoriesDto, ExcelSoftwareDto>();
            CreateMap<AssetAmortizationDetailViewDto, AssetAmortizationRequestDetailView>().ReverseMap();
            CreateMap<ExcelAmortizationReportDto, AssetAmortizationRequestDetailView>().ReverseMap();
            CreateMap<AssetRepairMaintenanceItemViewDto, AssetRepairMaintenanceItemView>().ReverseMap();
            CreateMap<TransferReportViewDto, TransferDetailsView>().ReverseMap();
            CreateMap<AssetDisposalRequestDetailViewDto, AssetDisposalRequestDetailView>().ReverseMap();
            CreateMap<AssetProcurementDetailViewDto, AssetProcurementDetailView>().ReverseMap();
            CreateMap<AssetProcurementYearlySummaryDto, AssetProcurementYearlySummaryView>().ReverseMap();
            CreateMap<UserAccessoryTransactionViewDto, UserAccessoryTransactionView>().ReverseMap();



            CreateMap<ViewAssetInventory, ViewAssetInventoryDto>();
            CreateMap<ViewAssetInventoriesMaster, ViewAssetInventoriesMasterDto>();
            CreateMap<ViewAssetInventoriesMaster, RepairMaintenanceAssetInventoryDto>();

            CreateMap<DateTime, DateTime>().ConvertUsing(d => DateTime.SpecifyKind(d, DateTimeKind.Utc));
        }
    }
}
