using AMS.Model.Entities.Views.Logistics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class WarehouseInfrastructureMasterViewConfiguration : IEntityTypeConfiguration<WarehouseInfrastructureMasterView>
    {
        public void Configure(EntityTypeBuilder<WarehouseInfrastructureMasterView> builder)
        {
            builder.ToView("V_WarehouseInfrastructureMaster");
            builder.HasNoKey();
        }
    }
}
