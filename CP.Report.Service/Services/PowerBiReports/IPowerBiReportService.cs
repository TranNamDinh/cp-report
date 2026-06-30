using CP.Report.Service.DTOs.EmbedReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Services.PowerBiReports
{
    public interface IPowerBiReportService
    {
        Task<EmbedReportResponse> GetReportAsync(string reportCode, CancellationToken cancellationToken);

        Task<EmbedReportResponse> GetReportByUserAsync(
            string reportCode,
            long reportDbId, CancellationToken cancellationToken);
    }
}
