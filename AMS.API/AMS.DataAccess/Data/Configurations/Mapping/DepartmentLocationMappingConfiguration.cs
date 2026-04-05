using AMS.Model.Entities.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    public class DepartmentLocationMappingConfiguration : IEntityTypeConfiguration<DepartmentLocationMapping>
    {
        public void Configure(EntityTypeBuilder<DepartmentLocationMapping> builder)
        {
            builder.HasNoKey();
        }
    }
}
