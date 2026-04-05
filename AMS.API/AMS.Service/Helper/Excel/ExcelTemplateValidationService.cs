using AMS.DataAccess.Data;
using AMS.Model.Entities.Masters;
using AMS.Model.Enums;
using AMS.Service.Utilities;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Helper.Excel
{
    public class ExcelTemplateValidationService(ApplicationDbContext context)
    {
        private readonly ApplicationDbContext _context = context;

        public async Task ApplyValidationsAsync(ExcelWorksheet worksheet, ExcelWorkbook workbook, TemplateType templateType)
        {
            // Ensure hidden "Lists" worksheet exists
            var listSheet = workbook.Worksheets.FirstOrDefault(ws => ws.Name == "Lists")
                            ?? workbook.Worksheets.Add("Lists");
            listSheet.Hidden = eWorkSheetHidden.VeryHidden;
            listSheet.Cells.Clear();

            int currentListColumn = 1;
            int dynamicRange = 2000;
            switch (templateType)
            {
                
                case TemplateType.IT:

                    currentListColumn = 1;

                    // D → Asset Status
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.AssetStatus,
                        a => a.StatusName.Trim(),
                        listSheet,
                        worksheet,
                        "AssetsStatus",
                        $"D2:D{dynamicRange}",
                        currentListColumn++);

                    // E → Asset Names
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.AssetMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "AssetName",
                        $"E2:E{dynamicRange}",
                        currentListColumn++);

                    // F → Branch
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.BranchMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Branch",
                        $"F2:F{dynamicRange}",
                        currentListColumn++);

                    // G → Location
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.LocationMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Location",
                        $"G2:G{dynamicRange}",
                        currentListColumn++);

                    // H → Department
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.DepartmentMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Department",
                        $"H2:H{dynamicRange}",
                        currentListColumn++);

                    // I → Brand
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.BrandMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Brand",
                        $"I2:I{dynamicRange}",
                        currentListColumn++);

                    // J → Model
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.ModelMasters.Where(a => !a.IsDeleted),
                        a => a.Model.Trim(),
                        listSheet,
                        worksheet,
                        "Model",
                        $"J2:J{dynamicRange}",
                        currentListColumn++);

                    // P → Condition  (FIXED: P column instead of Q)
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.ConditionMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Condition",
                        $"Q2:Q{dynamicRange}",  // ✔ Correct column
                        currentListColumn++);

                    break;

                case TemplateType.Logistics:
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.OwnershipMasters.Where(c => !c.IsDeleted),
                        c => c.Code.Trim(), listSheet, worksheet, "Ownership", $"C2:C{dynamicRange}", currentListColumn++);

                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.AcquisitionTypeMasters.Where(c => !c.IsDeleted),
                        c => c.Name.Trim(), listSheet, worksheet, "Acquisition", $"D2:D{dynamicRange}", currentListColumn++);

                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.WareHouseMasters
                            .Where(c => !c.IsDeleted)
                            .AsEnumerable(),
                        c => $"{c.Name.Trim()}#({c.PlantCode}-{c.FixSpace})",
                        listSheet, worksheet, "Warehouse", $"E2:E{dynamicRange}", currentListColumn++);

                    await ExcelWorksheetUtility.AddDropdownFromDb(
                       _context.VendorMasters
                           .Where(c => !c.IsDeleted)
                           .AsEnumerable(),
                       c => $"{c.Name.Trim()}#({c.SAPCode})",
                       listSheet, worksheet, "CFA", $"F2:F{dynamicRange}", currentListColumn++);

                    await ExcelWorksheetUtility.AddDropdownFromDb(
                     _context.AssetMasters.Where(c => !c.IsDeleted),
                     c => c.Name.Trim(), listSheet, worksheet, "AssetName", $"G2:G{dynamicRange}", currentListColumn++);

                    await ExcelWorksheetUtility.AddDropdownFromDb(
                     _context.BrandMasters.Where(c => !c.IsDeleted),
                     c => c.Name.Trim(), listSheet, worksheet, "Brand", $"H2:H{dynamicRange}", currentListColumn++);

                    var yesNoValues = new List<string> { "Yes", "No" };
                    ExcelWorksheetUtility.AddDropdownList(listSheet, worksheet, "YesNoList", yesNoValues, $"I2:I{dynamicRange}", currentListColumn++);

                    await ExcelWorksheetUtility.AddDropdownFromDb(
                     _context.ModelMasters.Where(c => !c.IsDeleted),
                     c => c.Model.Trim(), listSheet, worksheet, "Model", $"J2:J{dynamicRange}", currentListColumn++);

                    ExcelWorksheetUtility.AddDropdownList(listSheet, worksheet, "YesNoList_SerialBased", yesNoValues,
                     $"K2:K{dynamicRange}", currentListColumn++);


                    var purchaseDateRange = $"N2:N{dynamicRange}";
                    //var endOfLifeDateRange = $"M2:M{dynamicRange}";

                    // Date format
                    worksheet.Cells[purchaseDateRange].Style.Numberformat.Format = "dd-MM-yyyy";
                    //worksheet.Cells[endOfLifeDateRange].Style.Numberformat.Format = "dd-MM-yyyy";

                    // Data Validation for dd-MM-yyyy
                    var dvPurchase = worksheet.DataValidations.AddCustomValidation(purchaseDateRange);
                    dvPurchase.Formula.ExcelFormula = "AND(ISNUMBER(DATEVALUE(TEXT(N2,\"dd-mm-yyyy\"))),LEN(L2)=10)";
                    dvPurchase.ShowErrorMessage = true;
                    dvPurchase.ErrorTitle = "Invalid Date Format";
                    dvPurchase.Error = "Date must be in format dd-MM-yyyy (e.g., 15-03-2025).";

                    //var dvEndLife = worksheet.DataValidations.AddCustomValidation(endOfLifeDateRange);
                    //dvEndLife.Formula.ExcelFormula = "AND(ISNUMBER(DATEVALUE(TEXT(M2,\"dd-mm-yyyy\"))),LEN(M2)=10)";
                    //dvEndLife.ShowErrorMessage = true;
                    //dvEndLife.ErrorTitle = "Invalid Date Format";
                    //dvEndLife.Error = "Date must be in format dd-MM-yyyy (e.g., 15-03-2025).";


                    await ExcelWorksheetUtility.AddDropdownFromDb(
                     _context.LocationMasters.Where(c => !c.IsDeleted),
                     c => c.Name.Trim(), listSheet, worksheet, "Location", $"Q2:Q{dynamicRange}", currentListColumn++);
                    break;

                case TemplateType.HR:
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.AssetMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "AssetName",
                        $"E2:E{dynamicRange}",
                        currentListColumn++);

                    // Populate dropdown for Branches in column F
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.BranchMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Branch",
                        $"F2:F{dynamicRange}",
                        currentListColumn++);

                    // Populate dropdown for Locations in column G
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.LocationMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Location",
                        $"G2:G{dynamicRange}",
                        currentListColumn++);

                    // Populate dropdown for Departments in column H
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.DepartmentMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Department",
                        $"H2:H{dynamicRange}",
                        currentListColumn++);

                    // Populate dropdown for Brands in column I
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.BrandMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Brand",
                        $"I2:I{dynamicRange}",
                        currentListColumn++);

                    // Populate dropdown for Models in column J
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.ModelMasters.Where(a => !a.IsDeleted),
                        a => a.Model.Trim(),
                        listSheet,
                        worksheet,
                        "Model",
                        $"J2:J{dynamicRange}",
                        currentListColumn++);

                    // Populate dropdown for Conditions in column P
                    await ExcelWorksheetUtility.AddDropdownFromDb(
                        _context.ConditionMasters.Where(a => !a.IsDeleted),
                        a => a.Name.Trim(),
                        listSheet,
                        worksheet,
                        "Condition",
                        $"Q2:Q{dynamicRange}",
                        currentListColumn++);
                    break;
                default:
                    throw new ArgumentException($"Invalid template type: {templateType}");
            }
        }



    }

}
