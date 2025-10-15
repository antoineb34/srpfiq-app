using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using SRPFIQ_MVC.Interfaces;

namespace SRPFIQ_MVC.Services
{
    public class ApiClientService(IHttpClientFactory httpClientFactory, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : IApiClientService
    {
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        private readonly string? _clientName = configuration["ApiSettings:ClientName"];

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        private HttpClient CreateClient()
        {
            var client = _httpClientFactory.CreateClient(_clientName ?? throw new Exception("HttpClient name is not configured. This should never happen."));

            var token = _httpContextAccessor.HttpContext?.Request.Cookies["JWTToken"];
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        public async Task<T?> GetAsync<T>(string url)
        {
            try
            {
                var client = CreateClient();
                var response = await client.GetAsync(url);
                var body = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"GET {url} -> {(int)response.StatusCode} {response.ReasonPhrase}");
                if (!string.IsNullOrWhiteSpace(body)) Console.WriteLine($"Response body:\n{body}");

                if (!response.IsSuccessStatusCode) return default;

                return string.IsNullOrWhiteSpace(body)
                    ? default
                    : JsonSerializer.Deserialize<T>(body, JsonOpts);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Erreur HTTP (GET {url}) : {ex.Message}");
                return default;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur inattendue (GET {url}) : {ex.Message}");
                return default;
            }
        }

        public async Task<TResponse?> PostAsync<TRequest, TResponse>(string url, TRequest data)
        {
            try
            {
                var client = CreateClient();

                var json = JsonSerializer.Serialize(data, JsonOpts);
                Console.WriteLine($"POST {url}\nPayload:\n{json}");

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(url, content);

                var body = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"POST {url} -> {(int)response.StatusCode} {response.ReasonPhrase}");
                if (!string.IsNullOrWhiteSpace(body)) Console.WriteLine($"Response body:\n{body}");

                response.EnsureSuccessStatusCode();

                return string.IsNullOrWhiteSpace(body)
                    ? default
                    : JsonSerializer.Deserialize<TResponse>(body, JsonOpts)
                      ?? throw new InvalidOperationException($"POST to '{url}' returned null content.");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Erreur HTTP (POST {url}) : {ex.Message}");
                return default;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur inattendue (POST {url}) : {ex.Message}");
                return default;
            }
        }

        public async Task<TResponse?> PutAsync<TRequest, TResponse>(string url, TRequest data)
        {
            try
            {
                var client = CreateClient();

                var json = JsonSerializer.Serialize(data, JsonOpts);
                Console.WriteLine($"PUT {url}\nPayload:\n{json}");

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync(url, content);

                var body = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"PUT {url} -> {(int)response.StatusCode} {response.ReasonPhrase}");
                if (!string.IsNullOrWhiteSpace(body)) Console.WriteLine($"Response body:\n{body}");

                response.EnsureSuccessStatusCode();

                return string.IsNullOrWhiteSpace(body)
                    ? default
                    : JsonSerializer.Deserialize<TResponse>(body, JsonOpts)
                      ?? throw new InvalidOperationException($"PUT to '{url}' returned null content.");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Erreur HTTP (PUT {url}) : {ex.Message}");
                return default;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur inattendue (PUT {url}) : {ex.Message}");
                return default;
            }
        }

        public async Task<bool> DeleteAsync(string url)
        {
            try
            {
                var client = CreateClient();
                Console.WriteLine($"DELETE {url}");

                var response = await client.DeleteAsync(url);
                var body = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"DELETE {url} -> {(int)response.StatusCode} {response.ReasonPhrase}");
                if (!string.IsNullOrWhiteSpace(body)) Console.WriteLine($"Response body:\n{body}");

                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Erreur HTTP (DELETE {url}) : {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur inattendue (DELETE {url}) : {ex.Message}");
                return false;
            }
        }

        public async Task<TResponse?> PatchAsync<TRequest, TResponse>(string url, TRequest data)
        {
            try
            {
                var client = CreateClient();

                var json = JsonSerializer.Serialize(data, JsonOpts);
                Console.WriteLine($"PATCH {url}\nPayload:\n{json}");

                using var req = new HttpRequestMessage(new HttpMethod("PATCH"), url)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };

                var response = await client.SendAsync(req);
                var body = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"PATCH {url} -> {(int)response.StatusCode} {response.ReasonPhrase}");
                if (!string.IsNullOrWhiteSpace(body)) Console.WriteLine($"Response body:\n{body}");

                // Gérer les erreurs AVANT EnsureSuccessStatusCode
                if (!response.IsSuccessStatusCode)
                {
                    if (!string.IsNullOrWhiteSpace(body))
                    {
                        try
                        {
                            return JsonSerializer.Deserialize<TResponse>(body, JsonOpts);
                        }
                        catch { /* JSON pas valide ? pas grave */ }
                    }
                    // Si on ne peut pas désérialiser, on laisse l'exception se produire
                    response.EnsureSuccessStatusCode();
                }

                response.EnsureSuccessStatusCode();

                if (response.StatusCode == System.Net.HttpStatusCode.NoContent || string.IsNullOrWhiteSpace(body))
                {
                    if (typeof(TResponse) == typeof(bool))
                        return (TResponse)(object)true;
                    if (typeof(TResponse) == typeof(bool?))
                        return (TResponse)(object)(bool?)true;

                    return default;
                }

                return JsonSerializer.Deserialize<TResponse>(body, JsonOpts)
                       ?? throw new InvalidOperationException($"PATCH to '{url}' returned null content.");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Erreur HTTP (PATCH {url}) : {ex.Message}");
                return default;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur inattendue (PATCH {url}) : {ex.Message}");
                return default;
            }
        }


    }
}