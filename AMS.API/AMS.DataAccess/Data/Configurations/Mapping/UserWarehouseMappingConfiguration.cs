using AMS.Model.Entities.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    public class UserWarehouseMappingConfiguration : IEntityTypeConfiguration<UserWarehouseMapping>
    {
        public void Configure(EntityTypeBuilder<UserWarehouseMapping> builder)
        {
            builder.HasKey(x => new { x.UserId, x.WarehouseId });
        }
    }
}
