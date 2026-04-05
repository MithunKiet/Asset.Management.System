using AMS.Model.Entities.Views.Accessories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class AccessoryInventoryHeaderViewConfiguration : IEntityTypeConfiguration<AccessoryInventoryHeaderView>
    {
        public void Configure(EntityTypeBuilder<AccessoryInventoryHeaderView> builder)
        {
            builder.ToView("V_AccessoryInventoryHeaders");
        }
    }
}
