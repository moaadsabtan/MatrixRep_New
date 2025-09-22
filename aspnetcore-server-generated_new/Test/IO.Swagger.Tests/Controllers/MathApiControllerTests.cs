using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using IO.Swagger.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace IO.Swagger.Tests.Controllers
{
    public class MathApiControllerTests : IClassFixture<WebApplicationFactory<IO.Swagger.Startup>>
    {
        private readonly HttpClient _client;

        public MathApiControllerTests(WebApplicationFactory<IO.Swagger.Startup> factory)
        {
            _client = factory.CreateClient();
        }

        private async Task<string> GenerateJwt()
        {

            var loginBody = new { username = "test", password = "1234" };
            var content = new StringContent(JsonSerializer.Serialize(loginBody), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/login", content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("token").GetString()!;

        }

        [Fact]
        public async Task PostMath_WithoutJwt_Returns401()
        {
            var body = new { operation = "add", x = 1, y = 2 };
            var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/math", content);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task PostMath_WithoutHeader_Returns400()
        {
            var body = new { operation = "add", x = 1, y = 2 };
            var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/math");
            request.Content = content;
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await GenerateJwt());

            var response = await _client.SendAsync(request);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task PostMath_Addition_Returns200()
        {
            var mathRequest = new MathRequest
            {
                Operation = "Add",
                X = 5,
                Y = 7
            };
            var content = new StringContent(
                mathRequest.ToJson(), 
                Encoding.UTF8,
                "application/json"
            );

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/math");
            request.Content = content;
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await GenerateJwt());
            request.Headers.Add("xArithmeticOpID", "test-op-1");

            var response = await _client.SendAsync(request);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await response.Content.ReadAsStringAsync();
            Assert.Contains("result", json);
        }

        [Fact]
        public async Task PostMath_DivideByZero_Returns400()
        {
            var body = new { operation = "divide", x = 5, y = 0 };
            var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/math");
            request.Content = content;
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await GenerateJwt());
            request.Headers.Add("X-ArithmeticOp-ID", "test-op-2");

            var response = await _client.SendAsync(request);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
