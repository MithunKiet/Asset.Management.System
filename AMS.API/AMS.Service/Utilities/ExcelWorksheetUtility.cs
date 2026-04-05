using Microsoft.EntityFrameworkCore; // Add this
using OfficeOpenXml;
using System.Linq.Expressions;

namespace AMS.Service.Utilities
{
    public static class ExcelWorksheetUtility
    {
        public static async Task AddDropdownFromDb<T>(IQueryable<T> query,Expression<Func<T, string>> selector,ExcelWorksheet listSheet,ExcelWorksheet mainSheet,string listName,string targetRange,int currentListColumn)
        {
            var values = await query
                .Select(selector)
                .Where(v => v != null && v.Trim() != "")
                .Distinct()
                .OrderBy(v => v)
                .ToListAsync(); // Now works with EF Core
            if (values.Count == 0) return;
            AddDropdownList(listSheet, mainSheet, listName, values, targetRange, currentListColumn);
        }

        public static Task AddDropdownFromDb<T>(IEnumerable<T> source, Func<T, string> selector, ExcelWorksheet listSheet, ExcelWorksheet mainSheet, string listName, string targetRange, int currentListColumn)
        {
            var values = source
                .Select(selector)
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Distinct()
                .OrderBy(v => v)
                .ToList();

            if (values.Count == 0) return Task.CompletedTask;

            AddDropdownList(listSheet, mainSheet, listName, values, targetRange, currentListColumn);
            return Task.CompletedTask;
        }


        public static void AddDropdownList(ExcelWorksheet listSheet,ExcelWorksheet mainSheet,string listName,List<string> values,string targetRange,int listColumn)
        {
            // Place values in hidden list sheet
            for (int i = 0; i < values.Count; i++)
            {
                listSheet.Cells[i + 1, listColumn].Value = values[i];
            }
            // Create named range
            var namedRange = listSheet.Cells[1, listColumn, values.Count, listColumn];
            mainSheet.Workbook.Names.Add(listName, namedRange);
            // Apply validation
            var validation = mainSheet.DataValidations.AddListValidation(targetRange);
            validation.Formula.ExcelFormula = listName;
            validation.ShowErrorMessage = true;
            validation.ErrorStyle = OfficeOpenXml.DataValidation.ExcelDataValidationWarningStyle.stop;
            validation.ErrorTitle = "Invalid value";
            validation.Error = $"Please select a valid value from the {listName} list.";
        }
        public static async Task AddDropdownFromDbSafe<T>(
    IQueryable<T> query,
    Func<T, string> selector,
    ExcelWorksheet listSheet,
    ExcelWorksheet targetSheet,
    string listName,
    string targetRangeAddress,
    int listColumn)
        {
            // FIRST: Execute query in DB (IQueryable → List<T>)
            var dbItems = await query.ToListAsync();

            // THEN: Apply selector safely (IEnumerable → List<string>)
            var items = dbItems
                .Select(selector)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            // If empty → Skip dropdown (Avoid Excel corruption)
            if (items.Count == 0)
                return;

            // Fill values in Lists sheet
            for (int row = 0; row < items.Count; row++)
            {
                listSheet.Cells[row + 1, listColumn].Value = items[row];
            }

            // Create named range
            var startCell = $"{GetExcelColumnName(listColumn)}1";
            var endCell = $"{GetExcelColumnName(listColumn)}{items.Count}";
            var listRangeAddress = $"Lists!{startCell}:{endCell}";

            // Add named range

            targetSheet.Workbook.Names.Add(listName, listSheet.Cells[listRangeAddress]);

            // Apply dropdown validation
            var validation = targetSheet.DataValidations
                .AddListValidation(targetSheet.Cells[targetRangeAddress].Address);


            validation.ShowErrorMessage = true;
            validation.Error = "Please select a valid value.";
            validation.Formula.ExcelFormula = listName;
        }

        private static string GetExcelColumnName(int columnNumber)
        {
            string columnName = string.Empty;

            while (columnNumber > 0)
            {
                int modulo = (columnNumber - 1) % 26;
                columnName = Convert.ToChar('A' + modulo) + columnName;
                columnNumber = (columnNumber - modulo) / 26;
            }

            return columnName;
        }


    }
}
