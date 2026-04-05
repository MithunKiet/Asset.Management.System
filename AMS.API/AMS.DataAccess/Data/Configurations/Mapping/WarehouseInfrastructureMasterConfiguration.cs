using AMS.Model.Entities.Masters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    public class WarehouseInfrastructureMasterConfiguration : IEntityTypeConfiguration<WarehouseInfrastructureMaster>
    {
        public void Configure(EntityTypeBuilder<WarehouseInfrastructureMaster> builder)
        {
            builder.HasKey(x => new { x.OrganizationId, x.WarehouseId, x.AssetMasterId });
        }
    }
}
