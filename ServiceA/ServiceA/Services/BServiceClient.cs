using System.Net.Http;
using System.Text.Json;

namespace ServiceA.Services
{
    public class BServiceClient
    {
        private readonly HttpClient _client;

        public BServiceClient(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("ServiceB");
        }

        public async Task<string> GetHelloAsync()
        {
            var response = await _client.GetAsync("api/test/hello");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
