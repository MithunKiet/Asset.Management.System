using AMS.Model.Entities.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    public class BranchLocationMappingConfiguration : IEntityTypeConfiguration<BranchLocationMapping>
    {
        public void Configure(EntityTypeBuilder<BranchLocationMapping> builder)
        {
            builder.HasKey(e => new { e.BranchId, e.LocationId });
        }
    }
}
