using Casper.Library.FileHelpers.Excel.Implements;
using Casper.Library.FileHelpers.Excel.Models;
using Casper.Library.Services;
using CP.Report.Persistence.Data;
using OfficeOpenXml;

namespace CP.Report.Application.Services
{
    [Service]
    public class EPlusExcelService : ExcelServices<SysDbReadContext>
    {
        public EPlusExcelService(IAppFolders appFolders, IExportUtil exportUtil, SysDbReadContext dbContext) : base(appFolders, exportUtil, dbContext)
        {
        }

        public FileDto CreateExcelTemplate<T>(string templateName, Action<ExcelPackage, T>? configure = null, T? parameter = default(T?))
        {
            try
            {
                return base.CreateExcelTemplate<T>(templateName, configure, parameter);
            }
            catch (Exception e)
            {
                return null!;
            }
        }

        public void AddHeader(ExcelWorksheet sheet, int rowIndex, params string[] headerTexts)
        {
            base.AddHeader(sheet, rowIndex, headerTexts);
        }

        public void AddObjects<T>(ExcelWorksheet sheet, int startRowIndex, int startColumnIndex, IEnumerable<T> items, params Func<T, object?>[] selectors)
        {
            base.AddObjects<T>(sheet, startRowIndex, startColumnIndex, items, selectors);
        }

        public void AddListValidation(ExcelWorksheet sheet, string columnLetter, List<string> listData, int fromRow, int toRow)
        {
            base.AddListValidation(sheet, columnLetter, listData, fromRow, toRow);
        }

        public void AutoFit(ExcelWorksheet sheet)
        {
            base.AutoFit(sheet);
        }


    }
}
