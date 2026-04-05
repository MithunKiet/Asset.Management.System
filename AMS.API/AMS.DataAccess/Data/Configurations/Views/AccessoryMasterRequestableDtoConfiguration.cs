using AMS.Model.Dto.MasterDto;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class AccessoryMasterRequestableDtoConfiguration : IEntityTypeConfiguration<AccessoryMasterRequestableDto>
    {
        public void Configure(EntityTypeBuilder<AccessoryMasterRequestableDto> builder)
        {
            builder.ToView("V_AccessoryMasterRequestable");
        }
    }
}
