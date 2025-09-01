using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace DesafioThreeo.Service
{
    public class QueryService : IQueryService
    {
        private readonly HttpClient _httpClient;
        private readonly string _vectorizeEndpointBase;

        public QueryService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _vectorizeEndpointBase = configuration["VectorizeEndpoint"];
        }

        public async Task<string> QueryAsync(string question)
        {
            var payload = new { question };
            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            var endpoint = $"{_vectorizeEndpointBase}/query";
            var response = await _httpClient.PostAsync(endpoint, content);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
    }
}