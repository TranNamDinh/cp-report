using Casper.Library.Constants;
using CP.Report.Application.Common.Models;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Application.Common.Extensions
{
    public static class EpPlusExcelExporterBase
    {

        // public static string LByCulture(string name)
        //{
        //    return this.L(name, _cul);
        //}

        public static string GetFormatTime(bool isShort = false)
        {

            return "MM/dd/yyyy hh:mm:ss";
        }
        public static ExportExcelResult CreateExcelPackage(
            string fileName,
            Action<ExcelPackage> creator)
        {
            using var excelPackage = new ExcelPackage();
            creator(excelPackage);

            return new ExportExcelResult
            {
                FileName = fileName,
                FileType = MimeTypeNames.ExcelOpenXml,
                FileBytes = excelPackage.GetAsByteArray()
            };
        }

        public static void AddHeader(ExcelWorksheet sheet, params string[] headerTexts)
        {
            if (headerTexts.IsNullOrEmpty())
            {
                return;
            }

            for (var i = 0; i < headerTexts.Length; i++)
            {
                AddHeader(sheet, i + 1, headerTexts[i]);
            }
        }

        public static void AddHeader(ExcelWorksheet sheet, int columnIndex, string headerText)
        {
            sheet.Cells[1, columnIndex].Value = headerText;
            sheet.Cells[1, columnIndex].Style.Font.Bold = true;
        }

        public static void AddHeader(ExcelWorksheet sheet, int rowIndex, params string[] headerTexts)
        {
            if (headerTexts.IsNullOrEmpty())
            {
                return;
            }

            for (var i = 0; i < headerTexts.Length; i++)
            {
                AddHeader(sheet, rowIndex, i + 1, headerTexts[i]);
            }
        }
        public static void AddHeader(ExcelWorksheet sheet, int rowIndex, Color color, params string[] headerTexts)
        {
            if (headerTexts.IsNullOrEmpty())
            {
                return;
            }

            for (var i = 0; i < headerTexts.Length; i++)
            {
                AddHeader(sheet, rowIndex, i + 1, headerTexts[i], color);
            }
        }

        public static void AddHeader(ExcelWorksheet sheet, int rowIndex, int columnIndex, string headerText)
        {
            sheet.Cells[rowIndex, columnIndex].Value = headerText;
            sheet.Cells[rowIndex, columnIndex].Style.Font.Bold = true;
        }
        public static void AddHeader(ExcelWorksheet sheet, int rowIndex, int columnIndex, string headerText, Color color)
        {
            sheet.Cells[rowIndex, columnIndex].Value = headerText;
            sheet.Cells[rowIndex, columnIndex].Style.Font.Bold = true;
            sheet.Cells[rowIndex, columnIndex].Style.Fill.PatternType = ExcelFillStyle.MediumGray;
            sheet.Cells[rowIndex, columnIndex].Style.Fill.BackgroundColor.SetColor(color);
            sheet.Cells[rowIndex, columnIndex].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
        }


        public static void AddObjects<T>(ExcelWorksheet sheet, int startRowIndex, IList<T> items, params Func<T, object>[] propertySelectors)
        {
            if (items.IsNullOrEmpty() || propertySelectors.IsNullOrEmpty())
            {
                return;
            }

            for (var i = 0; i < items.Count; i++)
            {
                for (var j = 0; j < propertySelectors.Length; j++)
                {
                    sheet.Cells[i + startRowIndex, j + 1].Value = propertySelectors[j](items[i]);
                }
            }
        }
        public static void AddObjects<T>(ExcelWorksheet sheet, int startRowIndex, int startColIndex, IList<T> items, params Func<T, object>[] propertySelectors)
        {
            if (items.IsNullOrEmpty() || propertySelectors.IsNullOrEmpty())
            {
                return;
            }

            for (var i = 0; i < items.Count; i++)
            {
                for (var j = 0; j < propertySelectors.Length; j++)
                {
                    sheet.Cells[i + startRowIndex, j + 1 + startColIndex].Value = propertySelectors[j](items[i]);
                }
            }
        }
        public static void Save(ExcelPackage excelPackage, ExportExcelDto file)
        {
            var downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            downloadsPath = Path.Combine(downloadsPath, "Downloads");

            var filePath = Path.Combine(downloadsPath, file.FileToken);
            excelPackage.SaveAs(new FileInfo(filePath));
        }

        public static void AutoFit(ExcelWorksheet sheet)
        {
            for (int i = 1; i <= sheet.Dimension.End.Column; i++)
            {
                sheet.Column(i).AutoFit();
            }
        }

        public static void CreateFomular(ExcelWorksheet sheet, int fromRow, int fromColumn, int toRow, int toColumn, List<string> validates, bool showErrorMessage)
        {
            var address = ExcelRange.GetAddress(fromRow, fromColumn, toRow, toColumn);
            var range = sheet.DataValidations.AddListValidation(address);
            foreach (var val in validates)
            {
                range.Formula.Values.Add(val);
            }

            range.ShowErrorMessage = showErrorMessage;
        }
    }
}
