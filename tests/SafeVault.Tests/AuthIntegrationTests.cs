using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace SafeVault.Tests
{
    public class AuthIntegrationTests : IClassFixture<WebApplicationFactory<SafeVault.Api.Program>>
    {
        private readonly HttpClient _client;

        public AuthIntegrationTests(WebApplicationFactory<SafeVault.Api.Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task InvalidLogin_ReturnsUnauthorized()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login", new { Username = "wrong", Password = "badpass" });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task UserCannotAccessAdminDashboard()
        {
            // Login as user
            var login = await _client.PostAsJsonAsync("/api/auth/login", new { Username = "user", Password = "userpass" });
            var token = await login.Content.ReadFromJsonAsync<TokenResponse>();
            _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token?.token);
            var response = await _client.GetAsync("/api/admin/dashboard");
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task AdminCanAccessAdminDashboard()
        {
            // Login as admin
            var login = await _client.PostAsJsonAsync("/api/auth/login", new { Username = "admin", Password = "adminpass" });
            var token = await login.Content.ReadFromJsonAsync<TokenResponse>();
            _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token?.token);
            var response = await _client.GetAsync("/api/admin/dashboard");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        private class TokenResponse
        {
            public string token { get; set; } = string.Empty;
        }
    }
}
