using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Utilities
{
    public static class CommonUtility
    {

        /// <summary>
        /// Validates if the input string is in "yyyy-MM" format.
        /// Example: "2025-09" ✅, "25-09" ❌
        /// </summary>
        /// <param name="input">MonthYear string</param>
        /// <returns>True if valid, False otherwise</returns>
        public static bool IsValidMonthYear(string input)
        {
            return DateTime.TryParseExact(
                input,
                "yyyy-MM",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _
            );
        }
        public static string MaskContactNumber(string contactNumber)
        {
            if (string.IsNullOrWhiteSpace(contactNumber))
                return contactNumber;

            // Keep last 4 digits visible
            int visibleDigits = 4;
            int maskLength = contactNumber.Length - visibleDigits;
            if (maskLength <= 0) return contactNumber;

            return new string('X', maskLength) + contactNumber.Substring(maskLength);
        }



    }
}
