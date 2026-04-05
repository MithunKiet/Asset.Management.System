using AMS.Model.Entities.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    public class DesignationDepartmentMappingConfiguration : IEntityTypeConfiguration<DesignationDepartmentMapping>
    {
        public void Configure(EntityTypeBuilder<DesignationDepartmentMapping> builder)
        {
            builder.HasKey(x => new { x.DesignationId, x.DepartmentId });
        }
    }
}
