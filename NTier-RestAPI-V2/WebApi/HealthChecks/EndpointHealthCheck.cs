using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace WebApi.HealthChecks
{
    public class EndpointHealthCheck : IHealthCheck
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public EndpointHealthCheck(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var client = _httpClientFactory.CreateClient();
            var loginUrl = "https://localhost:7067/api/Auth/Authenticate"; 
            var protectedUrls = new[]
            {
                "https://localhost:7067/api/Employees",
                "https://localhost:7067/api/Departments",
                "https://localhost:7067/api/Jobs"
            };
            try
            {
                var loginContent = new StringContent(
                    "{\"email\":\"admin@test.com\",\"password\":\"Admin123!\"}",
                    System.Text.Encoding.UTF8,
                    "application/json");
                var loginResponse = await client.PostAsync(loginUrl, loginContent, cancellationToken);
                if (!loginResponse.IsSuccessStatusCode)
                {
                    return HealthCheckResult.Unhealthy($"Login endpoint failed: {loginResponse.StatusCode}");
                }
                var loginJson = await loginResponse.Content.ReadAsStringAsync();
                
                var token = ExtractTokenFromJson(loginJson);
                if (string.IsNullOrEmpty(token))
                {
                    return HealthCheckResult.Unhealthy("Token could not be extracted from login response.");
                }
                
                var unhealthyEndpoints = new List<string>();
                foreach (var url in protectedUrls)
                {
                    var request = new HttpRequestMessage(HttpMethod.Get, url);
                    request.Headers.Add("Authorization", $"Bearer {token}");
                    var response = await client.SendAsync(request, cancellationToken);
                    if (!response.IsSuccessStatusCode)
                    {
                        unhealthyEndpoints.Add($"{url} (Status: {response.StatusCode})");
                    }
                }
                if (unhealthyEndpoints.Count == 0)
                {
                    return HealthCheckResult.Healthy("All protected endpoints are reachable with JWT.");
                }
                else
                {
                    return HealthCheckResult.Unhealthy($"Unhealthy endpoints: {string.Join(", ", unhealthyEndpoints)}");
                }
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy($"Endpoint health check failed: {ex.Message}");
            }
        }

        private string ExtractTokenFromJson(string json)
        {
            
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("Token", out var tokenElement))
                {
                    return tokenElement.GetString();
                }
            }
            catch { }
            return null;
        }
    }
}