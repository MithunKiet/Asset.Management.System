using AMS.Model.Entities.Views.Logistics.Disposal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class AssetDisposalRequestHeaderViewConfiguration : IEntityTypeConfiguration<AssetDisposalRequestHeaderView>
    {
        public void Configure(EntityTypeBuilder<AssetDisposalRequestHeaderView> builder)
        {
            builder.ToView("V_AssetDisposalRequestHeaders");
        }
    }
}
