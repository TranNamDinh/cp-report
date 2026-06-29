using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Application.Common.Models
{
    public class ImportExcelArgsBase
    {
        public string TableName { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public long? UserId { get; set; }
        public int? TenantId { get; set; }
        public string CurrentLanguage { get; set; }
        public Uri ApiUrl { get; set; }
    }
}
