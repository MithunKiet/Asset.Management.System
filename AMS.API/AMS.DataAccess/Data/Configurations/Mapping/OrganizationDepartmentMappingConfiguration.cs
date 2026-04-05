using AMS.Model.Entities.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    public class OrganizationDepartmentMappingConfiguration : IEntityTypeConfiguration<OrganizationDepartmentMapping>
    {
        public void Configure(EntityTypeBuilder<OrganizationDepartmentMapping> builder)
        {
            builder.HasNoKey();
        }
    }
}
