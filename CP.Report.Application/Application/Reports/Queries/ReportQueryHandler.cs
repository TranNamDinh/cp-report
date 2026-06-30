using CP.Report.Application.Abstractions.Messaging;
using CP.Report.Persistence.Data;
using CP.Report.Service.DTOs.EmbedReport;
using CP.Report.Service.Services.PowerBiReports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Application.Application.Reports.Queries
{
    internal class ReportQueryHandler : BaseHandler<ReportQuery, EmbedReportResponse>
    {
        private readonly IPowerBiReportService _powerBiReportService;
        public ReportQueryHandler(SysDbWriteContext appDbWriteContext,
            SysDbReadContext appDbReadContext, IPowerBiReportService powerBiReportService) : base(appDbWriteContext, appDbReadContext)
        {
            _powerBiReportService = powerBiReportService;
        }

        public override async Task<EmbedReportResponse> Handle(ReportQuery query, CancellationToken cancellationToken)
        {
            var report = await _powerBiReportService.GetReportAsync(query.ReportCode, cancellationToken);
            return report;
        }

    }
}
