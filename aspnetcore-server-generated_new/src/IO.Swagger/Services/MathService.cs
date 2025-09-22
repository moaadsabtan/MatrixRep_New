using IO.Swagger.Models;
using IO.Swagger.Settings;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace IO.Swagger.Services
{
    /// <summary>
    /// Provides arithmetic operations and caches results.
    /// Optionally enriches responses with metadata from Mockoon and can produce events to Kafka.
    /// </summary>
    public class MathService : IMathService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IHttpClientFactory _http;
        private readonly ILogger<MathService> _logger;
        private readonly IKafkaProducer _kafka;
        private readonly MockoonSettings _mock;

        /// <summary>
        /// Initializes a new instance of the <see cref="MathService"/> class.
        /// </summary>
        /// <param name="memoryCache">Memory cache for storing arithmetic results.</param>
        /// <param name="http">HTTP client factory for calling external services.</param>
        /// <param name="logger">Logger instance for logging.</param>
        /// <param name="kafka">Kafka producer for producing events.</param>
        /// <param name="mockoonOptions">Configuration settings for Mockoon service.</param>
        public MathService(IMemoryCache memoryCache,
                           IHttpClientFactory http,
                           ILogger<MathService> logger,
                           IKafkaProducer kafka,
                           IOptions<MockoonSettings> mockoonOptions)
        {
            _memoryCache = memoryCache;
            _http = http;
            _logger = logger;
            _kafka = kafka;
            _mock = mockoonOptions.Value;
        }

        /// <summary>
        /// Performs the specified arithmetic operation asynchronously.
        /// Caches the result and optionally enriches it with metadata.
        /// </summary>
        /// <param name="operation">The arithmetic operation to perform ("add", "subtract", "multiply", "divide").</param>
        /// <param name="x">The first numeric operand.</param>
        /// <param name="y">The second numeric operand.</param>
        /// <param name="requestId">A unique identifier for tracking the request.</param>
        /// <returns>
        /// A <see cref="Task"/> containing the <see cref="MathResponse"/> with the calculation result,
        /// or null if the operation is invalid or division by zero occurs.
        /// </returns>
        public async Task<MathResponse?> CalculateAsync(string operation, double x, double y, string requestId)
        {
            var key = $"{operation}:{x}:{y}";

            // Return cached result if available
            if (_memoryCache.TryGetValue(key, out MathResponse cached))
            {
                _logger.LogInformation("CacheHit {Key}", key);
                cached.Cached = true;
                return cached;
            }

            // Perform the calculation
            double result;
            switch (operation.ToLowerInvariant())
            {
                case "add": result = x + y; break;
                case "subtract": result = x - y; break;
                case "multiply": result = x * y; break;
                case "divide":
                    if (y == 0) return null;
                    result = x / y; break;
                default: return null;
            }

            // Optional metadata retrieval from Mockoon
            MathResponseMeta meta = null;
            try
            {
                var client = _http.CreateClient("mockoon");
                var resp = await client.GetAsync($"/api/meta/{operation}");
                if (resp.IsSuccessStatusCode)
                {
                    var json = await resp.Content.ReadAsStringAsync();
                    meta = JsonSerializer.Deserialize<MathResponseMeta>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Mockoon call failed");
            }

            // Create response
            var response = new MathResponse
            {
                RequestId = requestId,
                Operation = operation,
                X = x,
                Y = y,
                Result = result,
                Cached = false,
                Meta = meta,
                Timestamp = DateTime.UtcNow
            };

            // Cache the result for 30 seconds
            _memoryCache.Set(key, response, TimeSpan.FromSeconds(30));

            // Optional Kafka publishing (currently commented out)
            // await _kafka.ProduceAsync(new { requestId, operation, x, y, result, timestamp = DateTime.UtcNow });

            return response;
        }
    }
}
