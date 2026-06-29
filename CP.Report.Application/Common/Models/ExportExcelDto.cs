using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Application.Common.Models
{
    public class ExportExcelDto
    {
        public string FileName { get; set; }

        public string FileType { get; set; }

        public string FileToken { get; set; }
        public ExportExcelDto(string fileName, string fileType)
        {
            FileName = fileName;
            FileType = fileType;
            FileToken = Guid.NewGuid().ToString("N");
        }
    }

    public class ExportExcelResult
    {
        public string FileName { get; set; }
        public string FileType { get; set; }
        public byte[] FileBytes { get; set; }
    }
}
