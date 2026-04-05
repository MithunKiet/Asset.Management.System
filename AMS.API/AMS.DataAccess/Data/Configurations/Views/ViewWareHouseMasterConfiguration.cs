using AMS.Model.Entities.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class ViewWareHouseMasterConfiguration : IEntityTypeConfiguration<ViewWareHouseMaster>
    {
        public void Configure(EntityTypeBuilder<ViewWareHouseMaster> builder)
        {
            builder.ToView("V_WareHouseMasters");
        }
    }
}
