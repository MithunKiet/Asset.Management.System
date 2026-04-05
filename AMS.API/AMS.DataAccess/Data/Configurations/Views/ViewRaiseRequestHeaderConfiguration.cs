using AMS.Model.Entities.Views.RaiesRequest;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class ViewRaiseRequestHeaderConfiguration : IEntityTypeConfiguration<ViewRaiseRequestHeader>
    {
        public void Configure(EntityTypeBuilder<ViewRaiseRequestHeader> builder)
        {
            builder.ToView("V_RaiesRequestHeaders");
        }
    }
}
