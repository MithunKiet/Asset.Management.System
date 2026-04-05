using AMS.Model.Dto.MasterDto;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class UserGroupEmailMappingDtoConfiguration : IEntityTypeConfiguration<UserGroupEmailMappingDto>
    {
        public void Configure(EntityTypeBuilder<UserGroupEmailMappingDto> builder)
        {
            builder.HasNoKey();
            builder.ToView("V_UserGroupEmailMappings");
        }
    }
}
