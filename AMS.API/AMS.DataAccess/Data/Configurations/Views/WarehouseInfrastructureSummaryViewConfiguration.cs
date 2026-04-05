using AMS.Model.Entities.Views.Logistics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class WarehouseInfrastructureSummaryViewConfiguration : IEntityTypeConfiguration<WarehouseInfrastructureSummaryView>
    {
        public void Configure(EntityTypeBuilder<WarehouseInfrastructureSummaryView> builder)
        {
            builder.ToView("V_WarehouseInfrastructureSummary");
            builder.HasNoKey();
        }
    }
}
