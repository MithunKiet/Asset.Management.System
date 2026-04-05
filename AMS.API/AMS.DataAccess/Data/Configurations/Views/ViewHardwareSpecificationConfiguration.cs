using AMS.Model.Entities.Views.Asset;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class ViewHardwareSpecificationConfiguration : IEntityTypeConfiguration<ViewHardwareSpecification>
    {
        public void Configure(EntityTypeBuilder<ViewHardwareSpecification> builder)
        {
            builder.ToView("V_HardwareSpecifications");
        }
    }
}
