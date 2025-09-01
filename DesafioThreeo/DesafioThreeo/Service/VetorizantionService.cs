using System.Text;
using System.Text.Json;

namespace DesafioThreeo.Service
{
    public class VectorizationService : IVectorizationService
    {
        private readonly HttpClient _httpClient;
        private readonly string _vectorizeEndpointBase;

        public VectorizationService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _vectorizeEndpointBase = configuration["VectorizeEndpoint"]
                ?? throw new ArgumentNullException("VectorizeEndpoint not configured.");
        }

        public async Task NotifyAsync(string blobName)
        {
            var payload = new { blob_name = blobName };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var endpoint = $"{_vectorizeEndpointBase}/vectorize";
            var response = await _httpClient.PostAsync(endpoint, content);

            response.EnsureSuccessStatusCode();
        }
    }

}