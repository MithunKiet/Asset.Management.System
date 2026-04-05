using AMS.Model.Entities.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    public class VendorDepartmentMappingConfiguration : IEntityTypeConfiguration<VendorDepartmentMapping>
    {
        public void Configure(EntityTypeBuilder<VendorDepartmentMapping> builder)
        {
            builder.ToTable("VendorDepartmentMappings");
            builder.HasKey(e => new { e.VendorId, e.DepartmentId });
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.IsDeleted).HasDefaultValue(false);
        }
    }
}
