using AMS.Model.Entities.Logistics.Amortization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class AssetAmortizationRequestHeaderViewConfiguration : IEntityTypeConfiguration<AssetAmortizationRequestHeaderView>
    {
        public void Configure(EntityTypeBuilder<AssetAmortizationRequestHeaderView> builder)
        {
            builder.ToView("V_AssetAmortizationRequestHeaders");
        }
    }
}
