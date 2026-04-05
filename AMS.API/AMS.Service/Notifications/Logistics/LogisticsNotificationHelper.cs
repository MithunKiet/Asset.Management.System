using AMS.DataAccess.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace AMS.Service.Notifications.Logistics
{
    public static class LogisticsNotificationUtility
    {
 
        public static async Task<List<string>> ProcessCCNotificationEmailsAsync(int userId, List<string> manualCcEmails, ApplicationDbContext db)
        {
            var finalList = new List<string>();

            // manual CC first
            if (manualCcEmails != null)
                finalList.AddRange(manualCcEmails);

            // Dapper connection (independent)
            using (var conn = new SqlConnection(db.Database.GetConnectionString()))
            {
                await conn.OpenAsync();

                var ccFromDb = await conn.QueryAsync<string>(
                    "SP_GetLogisticsCCNotificationEmails",
                    new { UserId = userId },
                    commandType: CommandType.StoredProcedure
                );

                if (ccFromDb != null)
                    finalList.AddRange(ccFromDb);
            }

            // Cleanup, trim, distinct
            return [.. finalList
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)];
        }



    }
}
