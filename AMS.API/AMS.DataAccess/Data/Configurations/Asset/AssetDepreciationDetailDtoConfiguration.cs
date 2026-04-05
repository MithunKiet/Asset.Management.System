using AMS.Model.Dto.ViewDto.Asset;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Asset
{
    public class AssetDepreciationDetailDtoConfiguration : IEntityTypeConfiguration<AssetDepreciationDetailDto>
    {
        public void Configure(EntityTypeBuilder<AssetDepreciationDetailDto> builder)
        {
            builder.HasNoKey();
        }
    }
}
