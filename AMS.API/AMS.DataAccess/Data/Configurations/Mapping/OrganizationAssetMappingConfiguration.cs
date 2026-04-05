using AMS.Model.Entities.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    public class OrganizationAssetMappingConfiguration : IEntityTypeConfiguration<OrganizationAssetMapping>
    {
        public void Configure(EntityTypeBuilder<OrganizationAssetMapping> builder)
        {
            builder.HasNoKey();
        }
    }
}
