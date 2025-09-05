using System.Net.Http.Headers;
using System.Net;

namespace PRN231_WebApp.Helpers
{
    public class RefreshTokenHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _http;
        private readonly IConfiguration _cfg;
        public RefreshTokenHandler(IHttpContextAccessor http, IConfiguration cfg)
        { _http = http; _cfg = cfg; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage req, CancellationToken ct)
        {
            var res = await base.SendAsync(req, ct);

            if (res.StatusCode == HttpStatusCode.Unauthorized)
            {
                var refresh = _http.HttpContext!.Request.Cookies["RefreshToken"];
                if (string.IsNullOrEmpty(refresh)) return res;

                var apiBase = _cfg["ApiSettings:BaseUrl"];
                using var client = new HttpClient();
                var resp = await client.PostAsJsonAsync(
                    $"{apiBase}/api/AppUser/refresh",
                    new { refreshToken = refresh }, ct);

                if (!resp.IsSuccessStatusCode) return res;

                var pair = await resp.Content
                                     .ReadFromJsonAsync<TokenPair>(cancellationToken: ct);

                // ghi cookie mới
                var httpResp = _http.HttpContext.Response;
                httpResp.Cookies.Append("AccessToken", pair!.AccessToken,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTimeOffset.UtcNow.AddMinutes(15)
                    });
                httpResp.Cookies.Append("RefreshToken", pair.RefreshToken,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTimeOffset.UtcNow.AddDays(14)
                    });

                // replay request
                req.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", pair.AccessToken);
                res.Dispose();
                res = await base.SendAsync(req, ct);
            }
            return res;
        }

        private record TokenPair(string AccessToken, string RefreshToken);
    }

}
