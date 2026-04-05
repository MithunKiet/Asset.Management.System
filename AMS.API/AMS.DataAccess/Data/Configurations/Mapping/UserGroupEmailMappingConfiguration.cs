using AMS.Model.Entities.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    public class UserGroupEmailMappingConfiguration : IEntityTypeConfiguration<UserGroupEmailMapping>
    {
        public void Configure(EntityTypeBuilder<UserGroupEmailMapping> builder)
        {
            builder.HasKey(e => new { e.UserId, e.UserGroupDirectoryId });
        }
    }
}
