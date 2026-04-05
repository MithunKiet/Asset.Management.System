using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Helper
{
    public static class FinancialYearHelper
    {
        public static DateTime GetFinancialYearEndDate(string financialYear)
        {
            // Example: "2024-25"
            if (string.IsNullOrWhiteSpace(financialYear) || financialYear.Length != 7)
                throw new ArgumentException("Invalid Financial Year format.");

            // Take second part (25 → 2025)
            int endYear = 2000 + int.Parse(financialYear.Substring(5, 2));

            // Financial year always ends on 31 March
            return new DateTime(endYear, 3, 31);
        }

        public static string GetNextFinancialYear(string financialYear)
        {
            int startYear = int.Parse(financialYear.Substring(0, 4));
            return $"{startYear + 1}-{(startYear + 2).ToString().Substring(2)}";
        }
    }

}
