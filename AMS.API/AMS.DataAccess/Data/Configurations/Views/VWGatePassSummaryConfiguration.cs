using AMS.Model.Dto.GatePassDto;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class VWGatePassSummaryConfiguration : IEntityTypeConfiguration<VW_GatePassSummary>
    {
        public void Configure(EntityTypeBuilder<VW_GatePassSummary> builder)
        {
            builder.ToView("VW_GatePassSummary");
            builder.HasNoKey();
        }
    }
}
