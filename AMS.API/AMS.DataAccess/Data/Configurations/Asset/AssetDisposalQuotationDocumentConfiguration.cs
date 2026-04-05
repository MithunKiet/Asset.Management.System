using AMS.Model.Entities.Logistics.Disposal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Asset
{
    public class AssetDisposalQuotationDocumentConfiguration : IEntityTypeConfiguration<AssetDisposalQuotationDocument>
    {
        public void Configure(EntityTypeBuilder<AssetDisposalQuotationDocument> builder)
        {
            builder.HasOne(d => d.AssetDisposalRequestHeaders)
                .WithMany(h => h.QuotationDocument)
                .HasForeignKey(d => d.HeaderId);
        }
    }
}
