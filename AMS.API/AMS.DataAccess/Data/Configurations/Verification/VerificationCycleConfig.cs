using AMS.Model.Entities.AssetVerification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Verification
{
    public class VerificationCycleConfig : IEntityTypeConfiguration<VerificationCycle>
    {
        public void Configure(EntityTypeBuilder<VerificationCycle> builder)
        {
            builder.ToTable("VerificationCycles");
            builder.HasIndex(x => x.CycleMonth).IsUnique();
            builder.Property(x => x.CycleCode).HasMaxLength(30).IsRequired();
            builder.Property(x => x.Remarks).HasMaxLength(1000);
        }
    }
}
