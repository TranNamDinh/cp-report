// FIX CS0535: Implement đủ 2 method còn thiếu từ interface
using CP.Report.Service.DTOs.EmbedReport;
using CP.Report.Service.DTOs.PowerBiOptions;
using CP.Report.Service.Services.PowerBiEmbeds;
using Microsoft.Extensions.Options;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CP.Report.Service.Services.PowerBiReports
{
    public class PowerBiReportService : IPowerBiReportService
    {
        private readonly IPowerBiEmbedService _embedService;

        // Inject các config workspaceId, reportId, datasetId từ IConfiguration hoặc Options
        private readonly Guid _workspaceId;
        private readonly Guid _datasetId;
        private readonly IOptions<PowerBiOptionDto> _options;


        public PowerBiReportService(IPowerBiEmbedService embedService, IOptions<PowerBiOptionDto> options)
        {
            _embedService = embedService;
            _options = options;
            _workspaceId = options.Value.WorkspaceId;
            //_datasetId = options.Value.DatasetId;
        }

        /// <summary>
        /// Lấy embed token cho report theo reportId (string Guid)
        /// </summary>
        public async Task<EmbedReportResponse> GetReportAsync(
            string reportId,
            CancellationToken cancellationToken = default)
        {
            if (!Guid.TryParse(reportId, out var reportGuid))
                throw new ArgumentException($"reportId không hợp lệ: {reportId}", nameof(reportId));

            return await _embedService.GenerateEmbedTokenAsync(
                _workspaceId, reportGuid, _datasetId, cancellationToken);
        }

        /// <summary>
        /// Lấy embed token với RLS theo username và DB id của report
        /// (tra cứu reportId từ DB theo reportDbId — tuỳ chỉnh theo nghiệp vụ)
        /// </summary>
        public async Task<EmbedReportResponse> GetReportByUserAsync(
            string username,
            long reportDbId,
            CancellationToken cancellationToken = default)
        {
            // TODO: Tra cứu reportId (Guid) và roles từ DB theo reportDbId
            // Ví dụ giả định — thay bằng repository thực tế:
            var reportGuid = Guid.Empty; // = await _reportRepo.GetPbiReportIdAsync(reportDbId)
            var roles = new System.Collections.Generic.List<string>(); // = await _reportRepo.GetRolesAsync(reportDbId, username)

            return await _embedService.GenerateEmbedTokenWithRlsAsync(
                _workspaceId, reportGuid, _datasetId, username, roles, cancellationToken);
        }
    }
}