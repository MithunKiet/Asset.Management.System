using AMS.Model.Entities.AssetVerification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Verification
{
    public class VerificationCyclesDetailConfig : IEntityTypeConfiguration<VerificationCyclesDetail>
    {
        public void Configure(EntityTypeBuilder<VerificationCyclesDetail> builder)
        {
            builder.ToTable("VerificationCyclesDetails");
        }
    }
}
