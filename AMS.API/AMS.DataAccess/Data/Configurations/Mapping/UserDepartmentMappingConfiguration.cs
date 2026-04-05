using AMS.Model.Entities.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    public class UserDepartmentMappingConfiguration : IEntityTypeConfiguration<UserDepartmentMapping>
    {
        public void Configure(EntityTypeBuilder<UserDepartmentMapping> builder)
        {
            builder.HasKey(e => new { e.UserId, e.DepartmentId });
        }
    }
}
