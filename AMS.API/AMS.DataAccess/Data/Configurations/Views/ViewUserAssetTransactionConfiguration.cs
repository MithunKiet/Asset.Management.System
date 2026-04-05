using AMS.Model.Entities.Views.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AMS.DataAccess.Data.Configurations.Views
{
    public class ViewUserAssetTransactionConfiguration : IEntityTypeConfiguration<ViewUserAssetTransaction>
    {
        public void Configure(EntityTypeBuilder<ViewUserAssetTransaction> builder)
        {
            builder.ToView("V_UserAssetTransactions");
        }
    }
}
