using AMS.Model.Entities.Views.RaiesRequest;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class ViewRaiseRequestDetailConfiguration : IEntityTypeConfiguration<ViewRaiseRequestDetail>
    {
        public void Configure(EntityTypeBuilder<ViewRaiseRequestDetail> builder)
        {
            builder.ToView("V_RaiesRequestDetails");
        }
    }
}
