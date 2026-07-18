using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Azure.CostReport.Utilities.Contracts;
using Azure.CostReport.Utilities.Models;

namespace Azure.CostReport.Utilities.Services
{
    public class UnifiedExcelGenerationService : IUnifiedExcelGenerationService
    {
        public UnifiedExcelGenerationService() { }

        public byte[] GenerateUnifiedExcelBytes(List<ResourceGroupCost> testsub, string startDate, string endDate)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Cost Report");

            // ================= HEADER =================
            sheet.Cell(1, 1).Value = "Azure Resource Group Cost Report";
            var headerRange = sheet.Range(1, 1, 1, 6);
            headerRange.Merge();
            headerRange.Style.Font.SetBold().Font.SetFontSize(14);
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var monthText = DateTime.Parse(startDate).ToString("MMMM yyyy");
            sheet.Cell(3, 2).Value = "Month:";
            sheet.Cell(3, 3).Value = monthText;

            // ================= NORMALIZE RESOURCE GROUPS =================
            var allResourceGroups = testsub.Select(x => x.ResourceGroup)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                .ToList();

            List<ResourceGroupCost> NormalizeList(List<ResourceGroupCost> source)
            {
                var normalized = new List<ResourceGroupCost>();
                foreach (var rg in allResourceGroups)
                {
                    var existing = source.FirstOrDefault(x =>
                        string.Equals(x.ResourceGroup, rg, StringComparison.OrdinalIgnoreCase));
                    normalized.Add(existing ?? new ResourceGroupCost { ResourceGroup = rg, Cost = 0 });
                }
                return normalized;
            }


            testsub = NormalizeList(testsub);


            // ================= UNIFIED TABLE =================
            int headerRow = 6;
            sheet.Cell(headerRow, 1).Value = "Resource Group";

            sheet.Cell(headerRow, 3).Value = "Test Cost";

            sheet.Cell(headerRow, 5).Value = "Combined Total";

            var tableHeader = sheet.Range(headerRow, 1, headerRow, 5);
            tableHeader.Style.Font.SetBold();
            tableHeader.Style.Fill.BackgroundColor = XLColor.LightBlue;

            int row = headerRow + 1;

            foreach (var rg in allResourceGroups)
            {

                var testCost = testsub.First(x => x.ResourceGroup.Equals(rg, StringComparison.OrdinalIgnoreCase)).Cost;

                var total =  testCost;

                sheet.Cell(row, 1).Value = rg;
                sheet.Cell(row, 3).Value = testCost;
                sheet.Cell(row, 5).Value = total;

                sheet.Range(row, 2, row, 5).Style.NumberFormat.Format = "#,##0.00";
                row++;
            }

            // ================= TOTAL ROW =================
            sheet.Cell(row, 1).Value = "Total";

            sheet.Cell(row, 3).Value = testsub.Sum(x => x.Cost);

            sheet.Cell(row, 5).Value = testsub.Sum(x => x.Cost);

            sheet.Range(row, 2, row, 5).Style.NumberFormat.Format = "#,##0.00";
            var totalRowRange = sheet.Range(row, 1, row, 5);
            totalRowRange.Style.Font.SetBold();
            totalRowRange.Style.Fill.BackgroundColor = XLColor.LightYellow;

            // ================= FORMATTING =================
            var fullTableRange = sheet.Range(headerRow, 1, row, 5);
            fullTableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            fullTableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            sheet.Columns().AdjustToContents();

            // Save to memory and return bytes
            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }
    }
}
