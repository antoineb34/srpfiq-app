using SRPFIQ_MVC.Interfaces;
using System.Net.Http.Headers;

namespace SRPFIQ_MVC.Services
{
    public class ApiClientService(IHttpClientFactory httpClientFactory, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : IApiClientService
    {
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
        private readonly string _baseUrl = configuration.GetValue<string>("ApiSettings:BaseUrl") ?? throw new Exception("Base URL missing");
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        private HttpClient CreateClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(_baseUrl);
            
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JWTToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", token);
            }
            
            return client;
        }

        public async Task<T?> GetAsync<T>(string url)
        {
            var client = CreateClient();
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest data)
        {
            var client = CreateClient();
            var response = await client.PostAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<TResponse>();
            if (result == null)
            {
                throw new InvalidOperationException($"POST to '{url}' returned null content.");
            }

            return result;
        }

        public async Task<TResponse> PutAsync<TRequest, TResponse>(string url, TRequest data)
        {
            var client = CreateClient();
            var response = await client.PutAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<TResponse>();
            if (result == null)
            {
                throw new InvalidOperationException($"PUT to '{url}' returned null content.");
            }

            return result;
        }

        public async Task<bool> DeleteAsync(string url)
        {
            var client = CreateClient();
            var response = await client.DeleteAsync(url);
            return response.IsSuccessStatusCode;
        }
    }
}
