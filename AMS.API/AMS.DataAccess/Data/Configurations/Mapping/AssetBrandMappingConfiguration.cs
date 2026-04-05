using AMS.Model.Entities.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    public class AssetBrandMappingConfiguration : IEntityTypeConfiguration<AssetBrandMapping>
    {
        public void Configure(EntityTypeBuilder<AssetBrandMapping> builder)
        {
            builder.HasKey(e => new { e.AssetId, e.BrandId });
        }
    }
}
