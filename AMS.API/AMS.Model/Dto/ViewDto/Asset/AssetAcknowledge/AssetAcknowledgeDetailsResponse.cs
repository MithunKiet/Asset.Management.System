using AMS.Model.Dto.ViewDto.Accessory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Asset.AssetAcknowledge
{
    public record AssetAcknowledgeDetailsResponse
    {
        public ViewAssetInventoryDto CurrentAsset { get; set; }
        public ViewAssetInventoryDto PreviousAsset { get; set; }
        public AssetAcknowledgementTransactionDto  Transaction { get; set; }
        public AssetAcknowledgementDto AssetAcknowledgement { get; set; }
        public List<SoftwareInventoryDto> SoftwareInventories { get; set; } = new();
        public List<UserAccessoryTransactionViewDto> UserAccessoryTransaction { get; set; } = new();
        public AcknowledgedByUser CreatedBy { get; set; }
    }

    public record AcknowledgedByUser
    {
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
               
     }
}
