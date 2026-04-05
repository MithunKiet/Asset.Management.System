using AMS.Model.Entities.AssetVerification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Verification
{
    public class AssetVerificationRecordConfig : IEntityTypeConfiguration<AssetVerificationRecord>
    {
        public void Configure(EntityTypeBuilder<AssetVerificationRecord> builder)
        {
            builder.ToTable("AssetVerifications");
            builder.HasIndex(x => new { x.VerificationCycleId, x.AssetInventoryId }).IsUnique();
            builder.Property(x => x.Remarks).HasMaxLength(1000);
            builder.Property(x => x.BMComments).HasMaxLength(1000);
            builder.Property(x => x.FinalComments).HasMaxLength(1000);
            builder.Property(x => x.DamageImagePath).HasMaxLength(500);
            builder.HasOne(x => x.VerificationCycle)
                .WithMany(x => x.Verifications)
                .HasForeignKey(x => x.VerificationCycleId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
