using CP.Report.Application.Abstractions.Messaging;
using CP.Report.Service.DTOs.EmbedReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Application.Application.Reports.Queries
{
    public class ReportQuery : IQuery<EmbedReportResponse>
    {
        public string ReportCode { get; set; }
    }
}
