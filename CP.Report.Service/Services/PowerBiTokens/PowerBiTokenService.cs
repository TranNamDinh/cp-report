using CP.Report.Service.DTOs.PowerBiOptions;
using CP.Report.Service.DTOs.Tokens;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CP.Report.Service.Services.PowerBiTokens
{
    public class PowerBiTokenService : IPowerBiTokenService
    {
        private const string CacheKey = "POWERBI_ACCESS_TOKEN";

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IMemoryCache _memoryCache;
        private readonly PowerBiOptionDto _options;

        public PowerBiTokenService(
            IHttpClientFactory httpClientFactory,
            IMemoryCache memoryCache,
            IOptions<PowerBiOptionDto> options)
        {
            _httpClientFactory = httpClientFactory;
            _memoryCache = memoryCache;
            _options = options.Value;
        }

        public async Task<string> GetAccessTokenAsync(
            CancellationToken cancellationToken = default)
        {
            if (_memoryCache.TryGetValue(CacheKey, out string token))
            {
                return token;
            }

            var client = _httpClientFactory.CreateClient();

            var url =
                $"https://login.microsoftonline.com/{_options.TenantId}/oauth2/v2.0/token";

            var body = new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = _options.ClientId,
                ["client_secret"] = _options.ClientSecret,
                ["scope"] = "https://analysis.windows.net/powerbi/api/.default"
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new FormUrlEncodedContent(body)
            };

            request.Headers.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            using var response = await client.SendAsync(
                request,
                cancellationToken);

            var json = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"Cannot get Power BI Access Token.{Environment.NewLine}{json}");
            }

            var tokenResponse = JsonSerializer.Deserialize<TokenResponseDto>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (tokenResponse == null ||
                string.IsNullOrWhiteSpace(tokenResponse.AccessToken))
            {
                throw new Exception("Power BI Access Token is empty.");
            }

            // Cache trước khi hết hạn 5 phút
            var expire =
                TimeSpan.FromSeconds(Math.Max(tokenResponse.ExpiresIn - 300, 60));

            _memoryCache.Set(
                CacheKey,
                tokenResponse.AccessToken,
                expire);

            return tokenResponse.AccessToken;
        }
    }
}
