namespace SRPFIQ_MVC.Interfaces
{
    public interface ITokenStoreService
    {
        void SaveAccessToken(string accessToken, TimeSpan? ttl = null);
        void SaveRefreshToken(string refreshToken, TimeSpan? ttl = null);
        string? GetAccessToken();
        string? GetRefreshToken();
        void AttachBearer(HttpRequestMessage request);
        void Clear();
    }
}