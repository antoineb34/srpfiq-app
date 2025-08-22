using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SRPFIQ_MVC.Interfaces;
using System.Net.Http.Headers;

namespace SRPFIQ_MVC.Services
{
    public class ApiClientService(IHttpClientFactory httpClientFactory, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : IApiClientService
    {
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        private readonly string? _clientName = configuration["ApiSettings:ClientName"];

        private HttpClient CreateClient()
        {
            var client = _httpClientFactory.CreateClient(_clientName ?? throw new Exception("HttpClient name is not configured. This should never happen."));

            var token = _httpContextAccessor.HttpContext?.Request.Cookies["JWTToken"];
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        public async Task<T?> GetAsync<T>(string url)
        {
        //    var client = CreateClient();
        //    var response = await client.GetAsync(url);
        //    response.EnsureSuccessStatusCode();
        //    return await response.Content.ReadFromJsonAsync<T>();

            var client = CreateClient();
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return default;

            var content = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
                return default;

            return JsonConvert.DeserializeObject<T>(content);
        }

        public async Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest data)
        {
            var client = CreateClient();
            var response = await client.PostAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<TResponse>() ?? throw new InvalidOperationException($"POST to '{url}' returned null content.");
            return result;
        }

        public async Task<TResponse> PutAsync<TRequest, TResponse>(string url, TRequest data)
        {
            var client = CreateClient();
            try
            {
                var response = await client.PutAsJsonAsync(url, data);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Mise à jour réussie !");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Erreur API : {response.StatusCode} - {response.ReasonPhrase}");
                    Console.WriteLine("Contenu de l'erreur : " + errorContent);
                    return default;
                }
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<TResponse>() ?? throw new InvalidOperationException($"PUT to '{url}' returned null content.");
                return result;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine("Erreur de requête HTTP : " + ex.Message);
                return default;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur inattendue : " + ex.Message); return default;

            }

        }

        public async Task<bool> DeleteAsync(string url)
        {
            var client = CreateClient();
            var response = await client.DeleteAsync(url);
            return response.IsSuccessStatusCode;
        }
    }
}
