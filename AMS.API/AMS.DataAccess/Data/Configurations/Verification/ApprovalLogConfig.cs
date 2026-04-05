using AMS.Model.Entities.AssetVerification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Verification
{
    public class ApprovalLogConfig : IEntityTypeConfiguration<ApprovalLog>
    {
        public void Configure(EntityTypeBuilder<ApprovalLog> builder)
        {
            builder.ToTable("ApprovalLogs");
            builder.Property(x => x.ActionByRole).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Comments).HasMaxLength(1000);
        }
    }
}
