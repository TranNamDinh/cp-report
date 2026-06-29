using CP.Report.Service.DTOs.EmbedReport;
using CP.Report.Service.Services.PowerBiTokens;
using Microsoft.PowerBI.Api;
using Microsoft.PowerBI.Api.Models;
using Microsoft.Rest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Services.PowerBiEmbeds
{
    public class PowerBiEmbedService : IPowerBiEmbedService
    {
        private const string PowerBiApiUrl = "https://api.powerbi.com/";

        private readonly IPowerBiTokenService _tokenService;

        public PowerBiEmbedService(
            IPowerBiTokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public async Task<EmbedReportResponse> GenerateEmbedTokenAsync(
            Guid workspaceId,
            Guid reportId,
            Guid datasetId,
            CancellationToken cancellationToken = default)
        {
            return await GenerateInternal(
                workspaceId,
                reportId,
                datasetId,
                null,
                null,
                cancellationToken);
        }

        public async Task<EmbedReportResponse> GenerateEmbedTokenAsync(
            Guid workspaceId,
            Guid reportId,
            Guid datasetId,
            string username,
            IList<string> roles,
            CancellationToken cancellationToken = default)
        {
            return await GenerateInternal(
                workspaceId,
                reportId,
                datasetId,
                username,
                roles,
                cancellationToken);
        }

        private async Task<EmbedReportResponse> GenerateInternal(
            Guid workspaceId,
            Guid reportId,
            Guid datasetId,
            string? username,
            IList<string>? roles,
            CancellationToken cancellationToken)
        {
            var accessToken =
                await _tokenService.GetAccessTokenAsync(cancellationToken);


            var credentials = new TokenCredentials(accessToken, "Bearer");

            var client = new PowerBIClient(
                credentials,
                new Uri("https://api.powerbi.com")
            );

            var report =
                await client.Reports.GetReportInGroupAsync(
                    workspaceId,
                    reportId,
                    cancellationToken);

            GenerateTokenRequest tokenRequest;

            if (string.IsNullOrWhiteSpace(username))
            {
                tokenRequest =
                    new GenerateTokenRequest(
                        TokenAccessLevel.View);
            }
            else
            {
                tokenRequest =
                    new GenerateTokenRequest(
                        TokenAccessLevel.View,
                        identities: new List<EffectiveIdentity>
                        {
                        new EffectiveIdentity(
                            username: username,
                            datasets: new List<string>
                            {
                                datasetId.ToString()
                            },
                            roles: roles?.ToList()
                        )
                        });
            }

            var embedToken =
                await client.Reports.GenerateTokenAsync(
                    workspaceId,
                    reportId,
                    tokenRequest,
                    cancellationToken);

            return new EmbedReportResponse
            {
                ReportId = reportId,
                WorkspaceId = workspaceId,
                DatasetId = datasetId,

                ReportName = report.Name,

                EmbedUrl = report.EmbedUrl,

                EmbedToken = embedToken.Token,

                Expiration = embedToken.Expiration ?? DateTime.UtcNow.AddHours(1)
            };
        }
    }
}
