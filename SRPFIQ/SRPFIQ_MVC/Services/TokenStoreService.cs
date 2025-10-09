using Microsoft.AspNetCore.Http;
using SRPFIQ_MVC.Interfaces;
using System.Net.Http.Headers;

namespace SRPFIQ_MVC.Services
{
    public sealed class TokenStoreService(IHttpContextAccessor accessor) : ITokenStoreService
    {
        private readonly IHttpContextAccessor _a = accessor;
        private const string AccessKey = "srpfiq.at";
        private const string RefreshKey = "srpfiq.rt";

        public void SaveAccessToken(string accessToken, TimeSpan? ttl = null)
            => SetCookie(AccessKey, accessToken, ttl);

        public void SaveRefreshToken(string refreshToken, TimeSpan? ttl = null)
            => SetCookie(RefreshKey, refreshToken, ttl);

        public string? GetAccessToken() => GetCookie(AccessKey);
        public string? GetRefreshToken() => GetCookie(RefreshKey);

        public void AttachBearer(HttpRequestMessage request)
        {
            var token = GetAccessToken();
            if (!string.IsNullOrWhiteSpace(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public void Clear()
        {
            var ctx = _a.HttpContext!;
            ctx.Response.Cookies.Delete(AccessKey);
            ctx.Response.Cookies.Delete(RefreshKey);
        }

        private void SetCookie(string key, string value, TimeSpan? ttl)
        {
            var ctx = _a.HttpContext!;
            ctx.Response.Cookies.Append(key, value, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.Add(ttl ?? TimeSpan.FromHours(1))
            });
        }
        private string? GetCookie(string key)
        {
            var ctx = _a.HttpContext!;
            return ctx.Request.Cookies.TryGetValue(key, out var v) ? v : null;
        }
    }
}
