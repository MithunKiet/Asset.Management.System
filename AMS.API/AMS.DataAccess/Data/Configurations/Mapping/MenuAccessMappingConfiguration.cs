using AMS.Model.Entities.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    public class MenuAccessMappingConfiguration : IEntityTypeConfiguration<MenuAccessMapping>
    {
        public void Configure(EntityTypeBuilder<MenuAccessMapping> builder)
        {
            builder.HasKey(e => new { e.RoleId, e.DepartmentId, e.OrganizationId });
        }
    }
}
