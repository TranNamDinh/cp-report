using Casper.Library.FileHelpers.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Common.Excels
{
    public class EPPlusExcelFactory : IExcelFactory
    {
        public IExcelProcess Create()
        {
            return new EPPlusExcelProcess();
        }

        public IExcelProcess Load(Stream inputStream)
        {
            return new EPPlusExcelProcess(inputStream);
        }

        public IExcelProcess Load(FileInfo file)
        {
            return new EPPlusExcelProcess(file);
        }
    }
}
