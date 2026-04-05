using ExcelDataReader;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Helper.Excel
{
    public class ExcelHelper
    {
        public static DataTable ConvertExcelToDataTable(Stream fileStream)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            using (var reader = ExcelReaderFactory.CreateReader(fileStream))
            {
                var result = reader.AsDataSet(new ExcelDataSetConfiguration
                {
                    ConfigureDataTable = (_) => new ExcelDataTableConfiguration
                    {
                        UseHeaderRow = true // Uses the first row as column headers
                    }
                });

                return result.Tables[0]; // Return first sheet as DataTable
            }
        }
        public static void NormalizeColumnNames(DataTable dt)
        {
            foreach (DataColumn column in dt.Columns)
            {
                column.ColumnName = column.ColumnName.Replace(" ", "").Trim();
                column.ColumnName = column.ColumnName.Replace("/", "").Trim();

            }
        }

        public static List<T> MapDataTableToList<T>(DataTable dt) where T : new()
        {
            NormalizeColumnNames(dt);
            var properties = typeof(T).GetProperties();
            return dt.AsEnumerable().Select(row =>
            {
                var obj = new T();
                foreach (var prop in properties)
                {
                    if (dt.Columns.Contains(prop.Name) && row[prop.Name] != DBNull.Value)
                    {
                        object value = row[prop.Name];

                        // ✅ Handle conversion for decimal? type
                        if (prop.PropertyType == typeof(decimal?) || prop.PropertyType == typeof(decimal))
                        {
                            if (value is double doubleValue)
                            {
                                value = Convert.ToDecimal(doubleValue);
                            }
                        }

                        // ✅ Handle conversion for DateTime? type
                        else if (prop.PropertyType == typeof(DateTime?) || prop.PropertyType == typeof(DateTime))
                        {
                            if (DateTime.TryParse(value.ToString(), out var dateValue))
                            {
                                value = dateValue;
                            }
                            else
                            {
                                value = null; // Invalid dates are set as null
                            }
                        }

                        prop.SetValue(obj, Convert.ChangeType(value, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType));
                    }
                }
                return obj;
            }).ToList();
        }

        public static void AddDropdownList(ExcelWorksheet listSheet, ExcelWorksheet targetSheet, string listName, List<string> values, string targetRange, int listColumn)
        {
            // 1. Write values into the hidden sheet (in the specified column)
            for (int i = 0; i < values.Count; i++)
            {
                listSheet.Cells[i + 1, listColumn].Value = values[i]; // e.g., B1:B100
            }

            // 2. Create data validation using formula pointing to the hidden list range
            var validation = targetSheet.DataValidations.AddListValidation(targetRange);
            validation.Formula.ExcelFormula = $"Lists!${GetExcelColumnName(listColumn)}$1:${GetExcelColumnName(listColumn)}${values.Count}";
            validation.ShowInputMessage = true;
            validation.PromptTitle = $"Select {listName}";
            validation.Prompt = $"Choose a valid {listName} from the dropdown.";
            validation.ShowErrorMessage = true;
            validation.ErrorTitle = "Invalid Entry";
            validation.Error = $"Please select a valid {listName} from the list.";
        }


        private static string GetExcelColumnName(int columnNumber)
        {
            const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string columnName = string.Empty;
            while (columnNumber > 0)
            {
                columnNumber--;
                columnName = letters[columnNumber % 26] + columnName;
                columnNumber /= 26;
            }
            return columnName;
        }

    }
}
