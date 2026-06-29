using Casper.Library.FileHelpers.Excel;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Common.Excels
{
    public class EPPlusExcelProcess : IExcelProcess
    {
        ExcelPackage _excelPackage;

        public EPPlusExcelProcess()
        {
            _excelPackage = new ExcelPackage();
        }

        public EPPlusExcelProcess(Stream inputStream)
        {
            _excelPackage = new ExcelPackage(inputStream);
        }

        public EPPlusExcelProcess(FileInfo file)
        {
            _excelPackage = new ExcelPackage(file);
        }

        public void ClearCell(int row, int col, string sheetName)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Cells[row, col].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
        }

        public void Dispose()
        {
            if (_excelPackage != null)
            {
                _excelPackage.Dispose();
            }
        }

        public int GetMaxRow(string sheetName)
        {
            if (string.IsNullOrEmpty(sheetName))
            {
                var workSheet = _excelPackage.Workbook.Worksheets.First();
                return workSheet.Dimension.End.Row;

            }
            else
            {
                var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
                return workSheet.Dimension.End.Row;
            }
        }

        public T GetValue<T>(int row, int col)
        {
            var workSheet = _excelPackage.Workbook.Worksheets.First();
            if (typeof(T) == typeof(DateTime))
            {
                return GetValueDateTimeWorkSheet<T>(row, col, workSheet);
            }
            return GetValueWorkSheet<T>(row, col, workSheet);
        }

        public T GetValue<T>(int row, int col, string sheetName)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            if (typeof(T) == typeof(DateTime) || typeof(T) == typeof(DateTime?))
            {
                return GetValueDateTimeWorkSheet<T>(row, col, workSheet);
            }
            return GetValueWorkSheet<T>(row, col, workSheet);
        }

        public T GetText<T>(int row, int col, string sheetName)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];

            return GetTextWorkSheet<T>(row, col, workSheet);
        }

        public void Save()
        {
            _excelPackage.Save();
        }

        public void SaveAs(FileInfo fileInfo)
        {
            _excelPackage.SaveAs(fileInfo);
        }

        public void SaveAs(Stream fileInfo)
        {
            _excelPackage.SaveAs(fileInfo);
        }

        public void SetBackGround(int row, int col, string sheetName, Color color)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Cells[row, col].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            workSheet.Cells[row, col].Style.Fill.BackgroundColor.SetColor(color);
        }

        public void SetValue<T>(int row, int col, string sheetName, T value)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Cells[row, col].Value = value;
        }
        public void SetValue<T>(string address, string sheetName, T value)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Cells[address].Value = value;
        }
        private T stringTo<T>(string value)
        {
            var t = typeof(T);
            if (t.IsGenericType && t.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
            {
                if (string.IsNullOrEmpty(value))
                {
                    return default(T);
                }

                t = Nullable.GetUnderlyingType(t);
            }
            return (T)Convert.ChangeType(value, t);
        }

        public void CreateFomular(string sheetName, string address, string validateListAddress)
        {
            var sheet = _excelPackage.Workbook.Worksheets[sheetName];
            var range = sheet.DataValidations.AddListValidation(address);
            range.Formula.ExcelFormula = validateListAddress;
        }

        private T GetValueWorkSheet<T>(int row, int col, ExcelWorksheet ws)
        {
            try
            {
                string value = ws.Cells[row, col].GetValue<string>();
                return stringTo<T>(value);
            }
            catch
            {
                return default(T);
            }
        }

        private T GetTextWorkSheet<T>(int row, int col, ExcelWorksheet ws)
        {
            string value = ws.Cells[row, col].Text;
            return stringTo<T>(value);
        }
        private T GetValueDateTimeWorkSheet<T>(int row, int col, ExcelWorksheet ws)
        {
            return ws.Cells[row, col].GetValue<T>();
        }
        public void SetFontColor(string address, string sheetName, Color color)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Cells[address].Style.Font.Color.SetColor(color);
        }

        public void SetBorder(int row, int col, string sheetName, OfficeOpenXml.Style.ExcelBorderStyle style)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Cells[row, col].Style.Border.BorderAround(style);
        }

        public void SetBorder(int fromRow, int fromCol, int toRow, int toCol, string sheetName, OfficeOpenXml.Style.ExcelBorderStyle style)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Cells[fromRow, fromCol, toRow, toCol].Style.Border.BorderAround(style);
        }

        public void SetTextBold(int fromRow, int fromCol, int toRow, int toCol, string sheetName)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Cells[fromRow, fromCol, toRow, toCol].Style.Font.Bold = true;
        }

        public void SetMerge(int fromRow, int fromCol, int toRow, int toCol, string sheetName)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Cells[fromRow, fromCol, toRow, toCol].Merge = true;
        }

        public void SetNumberFormat(int fromRow, int fromCol, int toRow, int toCol, string sheetName, string format)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Cells[fromRow, fromCol, toRow, toCol].Style.Numberformat.Format = format;
        }

        public void LoadFromDataTable(int fromRow, int fromCol, string sheetName, DataTable dt)
        {
            var sheet = _excelPackage.Workbook.Worksheets[sheetName];
            sheet.Cells[fromRow, fromCol].LoadFromDataTable(dt, false);
        }

        public void SetBorderAllCell(int fromRow, int fromCol, int toRow, int toCol, string sheetName, OfficeOpenXml.Style.ExcelBorderStyle style)
        {
            var sheet = _excelPackage.Workbook.Worksheets[sheetName];
            sheet.Cells[fromRow, fromCol, toRow, toCol].Style.Border.Bottom.Style = style;
            sheet.Cells[fromRow, fromCol, toRow, toCol].Style.Border.Top.Style = style;
            sheet.Cells[fromRow, fromCol, toRow, toCol].Style.Border.Left.Style = style;
            sheet.Cells[fromRow, fromCol, toRow, toCol].Style.Border.Right.Style = style;
        }

        public void RenameSheet(string oldName, string newName)
        {
            var sheet = _excelPackage.Workbook.Worksheets[oldName];
            sheet.Name = newName;

        }
        public void SetAlignment(int fromRow, int fromCol, int toRow, int toCol, string sheetName, OfficeOpenXml.Style.ExcelHorizontalAlignment alignment)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Cells[fromRow, fromCol, toRow, toCol].Style.HorizontalAlignment = alignment;
        }
        public void FitColumns(string sheetName)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Cells.AutoFitColumns();
        }

        public void SetWidthColumn(string sheetName, int index, double width)
        {
            var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
            workSheet.Column(index).Width = width;
        }

        public bool HasSheetName(string sheetName)
        {
            return _excelPackage.Workbook.Worksheets[sheetName] != null;
        }

        public string GetSheetName(int position)
        {
            try
            {
                return _excelPackage.Workbook.Worksheets[position].Name;
            }
            catch
            {
                return string.Empty;
            }
        }

        public string GetColumnAddressWithNumber(int row, int column)
        {
            var sheet = _excelPackage.Workbook.Worksheets.FirstOrDefault();
            return sheet.Cells[row, column].Address;
        }

        public string GetColumnNameWithNumber(int row, int column)
        {
            string nameHeader = string.Empty;
            var sheet = _excelPackage.Workbook.Worksheets.FirstOrDefault();
            if (sheet.Cells[row, column].Value != null)
            {
                nameHeader = sheet.Cells[row, column].Value.ToString();
            }
            return nameHeader;
        }

        public int GetMaxColumn(string sheetName)
        {
            if (string.IsNullOrEmpty(sheetName))
            {
                var workSheet = _excelPackage.Workbook.Worksheets.First();
                return workSheet.Dimension.End.Column;
            }
            else
            {
                var workSheet = _excelPackage.Workbook.Worksheets[sheetName];
                return workSheet.Dimension.End.Column;
            }
        }

        //public Image GetImageFromPostion(int row, int col)
        //{
        //    row = row - 1;
        //    col = col - 1;
        //    var listImage = _excelPackage.Workbook.Worksheets.First().Drawings;

        //    //var image = listImage[0];
        //    var image = listImage.Where(x => x.From.Column == col && x.From.Row == row && x.To.Column == col && x.To.Row == row).FirstOrDefault();
        //    if (image != null)
        //    {
        //        return (image as ExcelPicture).Image;
        //    }
        //    return null;
        //}

        public int? GetColumnByName(string sheetName, string columnName)
        {
            var sheet = _excelPackage.Workbook.Worksheets.FirstOrDefault(x => x.Name.Equals(sheetName));
            if (sheet == null)
            {
                return null;
            }
            return sheet.Cells["1:1"].First(c => c.Value.ToString() == columnName).Start.Column;
        }

    }
}
