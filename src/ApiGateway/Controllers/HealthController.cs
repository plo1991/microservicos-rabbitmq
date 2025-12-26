using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace ApiGateway.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<HealthController> _logger;

    public HealthController(IHttpClientFactory httpClientFactory, ILogger<HealthController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet("aggregate")]
    public async Task<IActionResult> GetAggregatedHealth()
    {
        var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
        
        var services = isDevelopment ? new[]
        {
            ("users", "http://localhost:5001/health"),
            ("products", "http://localhost:5002/health"),
            ("orders", "http://localhost:5003/health"),
            ("notifications", "http://localhost:5004/health")
        } : new[]
        {
            ("users", "http://user-service:8080/health"),
            ("products", "http://product-service:8080/health"),
            ("orders", "http://order-service:8080/health"),
            ("notifications", "http://notification-service:8080/health")
        };

        var healthStatus = new Dictionary<string, string>();

        foreach (var (name, url) in services)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(url);
                healthStatus[name] = response.IsSuccessStatusCode ? "Healthy" : "Unhealthy";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao verificar health do serviço {Service}", name);
                healthStatus[name] = "Unhealthy";
            }
        }

        return Ok(healthStatus);
    }
}

