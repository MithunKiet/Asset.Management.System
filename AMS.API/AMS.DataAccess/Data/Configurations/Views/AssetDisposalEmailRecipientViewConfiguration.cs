using AMS.Model.Entities.Views.Logistics.Disposal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class AssetDisposalEmailRecipientViewConfiguration : IEntityTypeConfiguration<AssetDisposalEmailRecipientView>
    {
        public void Configure(EntityTypeBuilder<AssetDisposalEmailRecipientView> builder)
        {
            builder.HasNoKey();
            builder.ToView("V_AssetDisposalEmailRecipients");
        }
    }
}
