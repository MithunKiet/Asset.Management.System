using AMS.Model.Entities.Assets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Asset
{
    public class AssetInventoryImportConfiguration : IEntityTypeConfiguration<AssetInventoryImport>
    {
        public void Configure(EntityTypeBuilder<AssetInventoryImport> builder)
        {
            builder.HasNoKey();
        }
    }
}
