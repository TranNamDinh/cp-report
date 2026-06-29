using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace CP.Report.Presentation.Middlewares
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // Bypass static files
            if (context.Request.Path.StartsWithSegments("/Temp/Downloads"))
            {
                await _next(context);
                return;
            }
            var rawHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (string.IsNullOrEmpty(rawHeader))
            {
                await _next(context);
                return;
            }

            var token = ExtractToken(rawHeader);

            if (!string.IsNullOrEmpty(token))
            {
                AttachUserToContext(context, token);
            }

            await _next(context);
        }

        private static string? ExtractToken(string rawHeader)
        {
            // Tách bỏ "Bearer " nếu có
            var token = rawHeader.Trim();
            if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                token = token.Substring("Bearer ".Length).Trim();

            // Loại bỏ dấu nháy, xuống dòng, khoảng trắng
            token = token.Trim('"', '\'', ' ');

            // URL decode (gateway có thể mã hoá)
            token = WebUtility.UrlDecode(token);

            // Nếu header chứa JSON kiểu {"access_token": "..."} thì lấy ra
            if (token.StartsWith("{") && token.Contains("access_token"))
            {
                try
                {
                    using var doc = JsonDocument.Parse(token);
                    if (doc.RootElement.TryGetProperty("access_token", out var prop))
                        token = prop.GetString() ?? token;
                }
                catch
                {
                    // ignore parse error
                }
            }

            return token;
        }


        private void AttachUserToContext(HttpContext context, string token)
        {
            try
            {
                // 🟢 Parse thủ công base64url
                var parts = token.Split('.');
                if (parts.Length < 2) return;

                var payload = DecodeBase64Url(parts[1]);
                var payloadJson = JsonDocument.Parse(payload);

                var identity = new ClaimsIdentity("ManualJwt");

                foreach (var prop in payloadJson.RootElement.EnumerateObject())
                {
                    var name = prop.Name;
                    var value = prop.Value.ToString();

                    identity.AddClaim(new Claim(name, value));

                    // Map một số field quen thuộc cho tiện
                    if (name == "sub" || name == "user_id" || name == "id")
                        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, value));
                    else if (name == "name" || name == "email")
                        identity.AddClaim(new Claim(ClaimTypes.Name, value));
                }

                context.User = new ClaimsPrincipal(identity);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[JwtMiddleware] Failed to parse token: {ex.Message}");
                // không throw — chỉ bỏ qua, context.User sẽ null
            }
        }
        private static string DecodeBase64Url(string input)
        {
            input = input.Replace('-', '+').Replace('_', '/');
            switch (input.Length % 4)
            {
                case 2: input += "=="; break;
                case 3: input += "="; break;
            }
            var bytes = Convert.FromBase64String(input);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
