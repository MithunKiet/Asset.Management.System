using AMS.Model.Entities.Views.Accessories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class AccessoryInventoryDetailViewConfiguration : IEntityTypeConfiguration<AccessoryInventoryDetailView>
    {
        public void Configure(EntityTypeBuilder<AccessoryInventoryDetailView> builder)
        {
            builder.ToView("V_AccessoryInventoryDetails");
        }
    }
}
