using AMS.Model.Entities.Logistics.Disposal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Asset
{
    public class AssetDisposalDocumentConfiguration : IEntityTypeConfiguration<AssetDisposalDocument>
    {
        public void Configure(EntityTypeBuilder<AssetDisposalDocument> builder)
        {
            builder.HasOne(d => d.AssetDisposalRequestHeaders)
                .WithMany(h => h.Documents)
                .HasForeignKey(d => d.HeaderId);
        }
    }
}
