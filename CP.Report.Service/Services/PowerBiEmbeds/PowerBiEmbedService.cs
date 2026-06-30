using CP.Report.Service.DTOs.EmbedReport;
using CP.Report.Service.Services.PowerBiTokens;
using Microsoft.PowerBI.Api;
using Microsoft.PowerBI.Api.Models;
using Microsoft.Rest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CP.Report.Service.Services.PowerBiEmbeds
{
    public class PowerBiEmbedService : IPowerBiEmbedService
    {
        private readonly IPowerBiTokenService _tokenService;

        private readonly string baseUrl = "https://api.powerbi.com/";

        public PowerBiEmbedService(IPowerBiTokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public async Task<EmbedReportResponse> GenerateEmbedTokenAsync(Guid workspaceId, Guid reportId, Guid datasetId, CancellationToken cancellationToken = default)
            => await GenerateInternal(workspaceId, reportId, datasetId, null, null, cancellationToken);

        public async Task<EmbedReportResponse> GenerateEmbedTokenWithRlsAsync(Guid workspaceId, Guid reportId, Guid datasetId, string username, List<string> roles, CancellationToken cancellationToken = default)
            => await GenerateInternal(workspaceId, reportId, datasetId, username, roles, cancellationToken);
        private async Task<EmbedReportResponse> GenerateInternal(
            Guid workspaceId,
            Guid reportId,
            Guid datasetId,
            string? username,
            List<string>? roles,
            CancellationToken cancellationToken)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync(cancellationToken);
            //var credentials = new TokenCredentials(accessToken, "Bearer");

            // [SỬA LỖI CS1503] Chỉ truyền credentials, SDK sẽ tự dùng base URL mặc định
            var client = new PowerBIClient(accessToken, new Uri(baseUrl));

            // 1. Lấy thông tin report
            var reportResponse = await client.Reports.GetReportInGroupAsync(workspaceId, reportId, cancellationToken);
            var report = reportResponse.Value;

            // 2. Khởi tạo GenerateTokenRequest
            var tokenRequest = new GenerateTokenRequest
            {
                AccessLevel = TokenAccessLevel.View,
                DatasetId = datasetId.ToString()
            };

            // 3. Xử lý Identity
            if (!string.IsNullOrEmpty(username))
            {
                var identity = new EffectiveIdentity { Username = username };
                identity.Datasets.Add(datasetId.ToString());

                if (roles != null)
                {
                    foreach (var role in roles)
                    {
                        identity.Roles.Add(role);
                    }
                }

                tokenRequest.Identities.Add(identity);
            }

            // 4. Tạo token
            var embedTokenResponse = await client.Reports.GenerateTokenInGroupAsync(workspaceId, reportId, tokenRequest, cancellationToken);
            var embedToken = embedTokenResponse.Value;

            return new EmbedReportResponse
            {
                ReportId = reportId,
                WorkspaceId = workspaceId,
                DatasetId = datasetId,
                ReportName = report.Name,
                EmbedUrl = report.EmbedUrl,
                EmbedToken = embedToken.Token,
                // [SỬA LỖI CS0023] Expiration là struct không null, không dùng toán tử ?, ??
                Expiration = embedToken.Expiration
            };
        }
    }
}