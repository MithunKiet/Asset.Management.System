using AMS.Model.Entities.Views.Logistics.Disposal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class AssetDisposalRequestDetailViewConfiguration : IEntityTypeConfiguration<AssetDisposalRequestDetailView>
    {
        public void Configure(EntityTypeBuilder<AssetDisposalRequestDetailView> builder)
        {
            builder.ToView("V_AssetDisposalRequestDetails");
        }
    }
}
