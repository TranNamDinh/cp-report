using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Common.Excels
{
    public interface IExcelFactory
    {
        IExcelProcess Load(Stream inputStream);
        IExcelProcess Load(FileInfo file);
        IExcelProcess Create();
    }
}
