using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace iTesterAutotests
{
    public class ApiClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        //private readonly JsonSerializerOptions _jsonOptions;

        public ApiClient()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(Config.ApiUrl)
            };

            var cookieHeader = $"{Config.AccessCookieName}={Config.AccessToken}";
            _httpClient.DefaultRequestHeaders.Add("Cookie", cookieHeader);

            //_jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
            //{
            //    PropertyNameCaseInsensitive = true
            //};
        }

        public Task<HttpResponseMessage> GetAsync(string url)
        {
            return _httpClient.GetAsync(url);
        }
        public Task<HttpResponseMessage> PutAsync<TRequest>(string url, TRequest request)
        {
            return _httpClient.PutAsJsonAsync(url, request/*, _jsonOptions*/);
        }
        public Task<HttpResponseMessage> PostAsync<TRequest>(string url, TRequest request)
        {
            return _httpClient.PostAsJsonAsync(url, request/*, _jsonOptions*/);
        }
        public Task<HttpResponseMessage> PatchAsync<TRequest>(string url, TRequest request)
        {
            return _httpClient.PatchAsJsonAsync(url, request/*, _jsonOptions*/);
        }
        public Task<HttpResponseMessage> DeleteAsync(string url)
        {
            return _httpClient.DeleteAsync(url/*, _jsonOptions*/);
        }

        public Task<TResponse?> ReadAsAsync<TResponse>(HttpResponseMessage response)
        {
            return response.Content.ReadFromJsonAsync<TResponse>(/*_jsonOptions*/);
        }

        public void SetBearerToken(string accessToken)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }
}
