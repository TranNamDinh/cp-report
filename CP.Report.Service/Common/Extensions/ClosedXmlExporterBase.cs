using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Common.Extensions
{
    public abstract class ClosedXmlExporterBase
    {
        protected XLWorkbook CreateWorkbook(string sheetName, Action<IXLWorksheet> creator)
        {
            var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add(sheetName);

            creator(ws);

            return wb;
        }

        protected void AddHeader(IXLWorksheet sheet, int rowIndex, params string[] headerTexts)
        {
            for (int i = 0; i < headerTexts.Length; i++)
            {
                var cell = sheet.Cell(rowIndex, i + 1);
                cell.Value = headerTexts[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.CornflowerBlue;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }
        }
        protected void AddObjects<T>(
            IXLWorksheet sheet,
            int startRowIndex,
            int startColumnIndex,
            IEnumerable<T> items,
            params Func<T, object?>[] selectors)
        {
            if (sheet == null) throw new ArgumentNullException(nameof(sheet));
            if (items == null) throw new ArgumentNullException(nameof(items));
            if (selectors == null || selectors.Length == 0) return;

            int row = startRowIndex;
            foreach (var item in items)
            {
                if (item == null) continue;
                for (int col = 0; col < selectors.Length; col++)
                {
                    var value = selectors[col]?.Invoke(item);
                    var cell = sheet.Cell(row, startColumnIndex + col + 1); // dùng startColumnIndex

                    cell.SetCellValue(value);
                }
                row++;
            }
        }

        protected void AddListValidation(IXLWorksheet sheet, string columnLetter, List<string> listData, int fromRow, int toRow)
        {
            if (sheet == null) throw new ArgumentNullException(nameof(sheet));
            if (string.IsNullOrWhiteSpace(columnLetter)) throw new ArgumentException("Column letter is required", nameof(columnLetter));
            if (listData == null || listData.Count == 0) return;

            // Nếu list ngắn và không có dấu phẩy, join vẫn ổn
            string listValues = string.Join(",", listData);
            var range = sheet.Range($"{columnLetter}{fromRow}:{columnLetter}{toRow}");
            var validation = range.CreateDataValidation();
            validation.List(listValues, true);

            validation.IgnoreBlanks = true;
            validation.ShowErrorMessage = true;
            validation.ErrorTitle = "Invalid value";
            validation.ErrorMessage = "Please select a value from the list.";
        }

        protected void AutoFit(IXLWorksheet sheet)
        {
            sheet.Columns().AdjustToContents();
        }

        protected byte[] Save(XLWorkbook workbook)
        {
            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }
    }

    public static class ClosedXmlExporterBaseExtension
    {

        /// <summary>
        /// Set value cho cell ClosedXML, xử lý tất cả kiểu phổ biến.
        /// </summary>
        public static void SetCellValue(this IXLCell cell, object value)
        {
            if (cell is null) return;
            switch (value)
            {
                case null:
                case DBNull:
                    cell.SetValue("");
                    break;
                case string s:
                    cell.SetValue(s);
                    break;
                case int i:
                    cell.SetValue(i);
                    break;
                case long l:
                    cell.SetValue(l);
                    break;
                case double d:
                    cell.SetValue(d);
                    break;
                case decimal m:
                    cell.SetValue((double)m);
                    break;
                case float f:
                    cell.SetValue((double)f);
                    break;
                case bool b:
                    cell.SetValue(b);
                    break;
                case DateTime dt:
                    cell.SetValue(dt);
                    cell.Style.DateFormat.Format = "yyyy-mm-dd hh:mm:ss";
                    break;
                default:
                    cell.SetValue(value.ToString() ?? "");
                    break;
            }
        }
    }
}
