using CP.Report.Service.DTOs.EmbedReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Services.PowerBiEmbeds
{
    public interface IPowerBiEmbedService
    {
        Task<EmbedReportResponse> GenerateEmbedTokenAsync(
        Guid workspaceId,
        Guid reportId,
        Guid datasetId,
        CancellationToken cancellationToken);

        Task<EmbedReportResponse> GenerateEmbedTokenWithRlsAsync(
            Guid workspaceId,
            Guid reportId,
            Guid datasetId,
            string username,
            List<string> roles,
            CancellationToken cancellationToken);
    }
}
