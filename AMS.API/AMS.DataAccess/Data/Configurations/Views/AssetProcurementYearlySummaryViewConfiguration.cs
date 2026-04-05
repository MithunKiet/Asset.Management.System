using AMS.Model.Entities.Views.Asset;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class AssetProcurementYearlySummaryViewConfiguration : IEntityTypeConfiguration<AssetProcurementYearlySummaryView>
    {
        public void Configure(EntityTypeBuilder<AssetProcurementYearlySummaryView> builder)
        {
            builder.HasNoKey();
        }
    }
}
