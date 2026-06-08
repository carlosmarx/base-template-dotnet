using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BaseTemplate.Application.Auth.Dtos;
using BaseTemplate.IntegrationTests.Infrastructure;
using FluentAssertions;

namespace BaseTemplate.IntegrationTests.Auth;

[Trait("Category", "Integration")]
public sealed class AuthFlowTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokens()
    {
        await factory.MigrateDbAsync();

        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "admin@template.local",
            password = "Admin@123456!"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadAsStringAsync();
        var json = JsonSerializer.Deserialize<JsonElement>(body, JsonOpts);
        json.GetProperty("success").GetBoolean().Should().BeTrue();
        json.GetProperty("data").GetProperty("accessToken").GetString().Should().NotBeNullOrWhiteSpace();
        json.GetProperty("data").GetProperty("refreshToken").GetString().Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Login_InvalidCredentials_Returns401()
    {
        await factory.MigrateDbAsync();

        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "admin@template.local",
            password = "WrongPassword!"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var body = await response.Content.ReadAsStringAsync();
        var json = JsonSerializer.Deserialize<JsonElement>(body, JsonOpts);
        json.GetProperty("success").GetBoolean().Should().BeFalse();
    }

    [Fact]
    public async Task Login_NonExistentUser_Returns401()
    {
        await factory.MigrateDbAsync();

        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "nobody@example.com",
            password = "Any@Pass1!"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_ThenRefresh_ReturnsNewTokens()
    {
        await factory.MigrateDbAsync();

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "admin@template.local",
            password = "Admin@123456!"
        });

        var loginBody = await loginResponse.Content.ReadAsStringAsync();
        var loginJson = JsonSerializer.Deserialize<JsonElement>(loginBody, JsonOpts);
        var refreshToken = loginJson.GetProperty("data").GetProperty("refreshToken").GetString()!;

        var refreshResponse = await _client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken
        });

        refreshResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var refreshBody = await refreshResponse.Content.ReadAsStringAsync();
        var refreshJson = JsonSerializer.Deserialize<JsonElement>(refreshBody, JsonOpts);
        refreshJson.GetProperty("data").GetProperty("accessToken").GetString()
            .Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_Returns401()
    {
        var response = await _client.GetAsync("/api/users");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithValidToken_Returns200()
    {
        await factory.MigrateDbAsync();

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "admin@template.local",
            password = "Admin@123456!"
        });

        var loginBody = await loginResponse.Content.ReadAsStringAsync();
        var loginJson = JsonSerializer.Deserialize<JsonElement>(loginBody, JsonOpts);
        var accessToken = loginJson.GetProperty("data").GetProperty("accessToken").GetString()!;

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _client.GetAsync("/api/users");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
