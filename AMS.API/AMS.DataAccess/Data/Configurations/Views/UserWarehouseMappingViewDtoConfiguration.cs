using AMS.Model.Dto.ViewDto;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class UserWarehouseMappingViewDtoConfiguration : IEntityTypeConfiguration<UserWarehouseMappingViewDto>
    {
        public void Configure(EntityTypeBuilder<UserWarehouseMappingViewDto> builder)
        {
            builder.HasNoKey();
            builder.ToView("V_UserWarehouseMappings");
        }
    }
}
