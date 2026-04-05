using AMS.Model.Entities.AssetVerification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Verification
{
    public class VerificationNotificationConfig : IEntityTypeConfiguration<VerificationNotification>
    {
        public void Configure(EntityTypeBuilder<VerificationNotification> builder)
        {
            builder.ToTable("Notifications");
            builder.Property(x => x.Subject).HasMaxLength(250).IsRequired();
            builder.Property(x => x.Channel).HasMaxLength(30).IsRequired();
            builder.Property(x => x.FailureReason).HasMaxLength(1000);
        }
    }
}
