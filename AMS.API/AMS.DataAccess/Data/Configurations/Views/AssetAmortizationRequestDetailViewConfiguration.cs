using AMS.Model.Entities.Logistics.Amortization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class AssetAmortizationRequestDetailViewConfiguration : IEntityTypeConfiguration<AssetAmortizationRequestDetailView>
    {
        public void Configure(EntityTypeBuilder<AssetAmortizationRequestDetailView> builder)
        {
            builder.ToView("V_AssetAmortizationRequestDetails");
        }
    }
}
