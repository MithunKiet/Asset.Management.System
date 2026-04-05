using AMS.Model.Dto.Request.Asset;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class AssetInventoryVerificationSummaryDtoConfiguration : IEntityTypeConfiguration<AssetInventoryVerificationSummaryDto>
    {
        public void Configure(EntityTypeBuilder<AssetInventoryVerificationSummaryDto> builder)
        {
            builder.ToView("V_AssetInventoryVerificationSummary");
        }
    }
}
