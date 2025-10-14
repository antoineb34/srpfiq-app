using System.Net.Http;
using SRPFIQ_MVC.Interfaces;

namespace SRPFIQ_MVC.Services
{
    public sealed class JwtAttachHandler(ITokenStoreService tokens) : DelegatingHandler
    {
        private readonly ITokenStoreService _tokens = tokens;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            _tokens.AttachBearer(request);
            return base.SendAsync(request, ct);
        }
    }
}
