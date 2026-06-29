using Casper.Library.FileHelpers.Excel.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Common.Excels
{
    public interface IExcelProcess : IDisposable
    {
        T GetValue<T>(int row, int col);
        T GetValue<T>(int row, int col, string sheetName);
        T GetText<T>(int row, int col, string sheetName);
        void SetValue<T>(int row, int col, string sheetName, T value);
        void SetValue<T>(string address, string sheetName, T value);
        void SetBackGround(int row, int col, string sheetName, Color color);
        void ClearCell(int row, int col, string sheetName);
        int GetMaxRow(string sheetName);
        void Save();
        void SaveAs(FileInfo fileInfo);
        void SaveAs(Stream fileInfo);
        void CreateFomular(string sheetName, string address, string validateListAddress);
        void SetFontColor(string address, string sheetName, Color color);
        void SetBorder(int row, int col, string sheetName, OfficeOpenXml.Style.ExcelBorderStyle style);
        void SetBorder(int fromRow, int fromCol, int toRow, int toCol, string sheetName, OfficeOpenXml.Style.ExcelBorderStyle style);
        void SetBorderAllCell(int fromRow, int fromCol, int toRow, int toCol, string sheetName, OfficeOpenXml.Style.ExcelBorderStyle style);
        void SetTextBold(int fromRow, int fromCol, int toRow, int toCol, string sheetName);
        void SetMerge(int fromRow, int fromCol, int toRow, int toCol, string sheetName);
        void SetNumberFormat(int fromRow, int fromCol, int toRow, int toCol, string sheetName, string format);
        void LoadFromDataTable(int fromRow, int fromCol, string sheetName, DataTable dt);
        void RenameSheet(string oldName, string newName);
        void SetAlignment(int fromRow, int fromCol, int toRow, int toCol, string sheetName, OfficeOpenXml.Style.ExcelHorizontalAlignment alignment);
        void FitColumns(string sheetName);
        void SetWidthColumn(string sheetName, int index, double width);
        bool HasSheetName(string sheetName);
        string GetSheetName(int position);

        int GetMaxColumn(string sheetName);

        string GetColumnNameWithNumber(int row, int column);
        string GetColumnAddressWithNumber(int row, int column);

        //Image GetImageFromPostion(int row, int col);
    }

    public static class IExcelProcessExts
    {
        public static void SaveError(this IExcelProcess excel, ImportExcelError errors, string sheetName, int errorCol, string address = "")
        {
            foreach (var item in errors)
            {
                //string error = string.Join(",", item.Value);
                //excel.ClearCell(item.Key, errorCol, sheetName);
                //excel.SetValue<string>(item.Key, errorCol, sheetName, error);
                //excel.FitColumns(sheetName);
                //excel.SetBackGround(item.Key, errorCol, sheetName, Color.Red);

                excel.SetValue<string>(item.Key, errorCol, sheetName, string.Join(",", item.Value));
            }
            if (address != "")
            {
                excel.SetFontColor(address, sheetName, Color.Red);
            }
            excel.FitColumns(sheetName);
            excel.Save();
        }

    }
}
