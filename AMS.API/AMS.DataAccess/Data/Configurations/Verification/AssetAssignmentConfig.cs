using AMS.Model.Entities.AssetVerification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Verification
{
    public class AssetAssignmentConfig : IEntityTypeConfiguration<AssetAssignment>
    {
        public void Configure(EntityTypeBuilder<AssetAssignment> builder)
        {
            builder.ToTable("AssetAssignments");
            builder.HasIndex(x => x.AssetInventoryId).IsUnique();
        }
    }
}
