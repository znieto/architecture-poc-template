using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ArchitecturePoc.IntegrationTests;

public sealed class ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ApiTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Theory]
    [InlineData("Development", "/openapi/v1.json", HttpStatusCode.OK)]
    [InlineData("Production", "/openapi/v1.json", HttpStatusCode.NotFound)]
    [InlineData("Production", "/health", HttpStatusCode.OK)]
    [InlineData("Production", "/missing", HttpStatusCode.NotFound)]
    public async Task RoutesRespectEnvironment(string environment, string path, HttpStatusCode expected)
    {
        using var host = _factory.WithWebHostBuilder(builder => builder.UseEnvironment(environment));
        using var client = host.CreateClient();
        using var response = await client.GetAsync(new Uri(path, UriKind.Relative), TestContext.Current.CancellationToken);
        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task QuotationExpiresAfterOneDay()
    {
        using var client = _factory.CreateClient();
        var token = TestContext.Current.CancellationToken;
        using var response = await client.PostAsJsonAsync(new Uri("/quotations/status", UriKind.Relative),
            new { issuedAt = DateTimeOffset.UnixEpoch, validityDays = 1 }, token);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Status>(token);
        Assert.Equal(new Status(DateTimeOffset.UnixEpoch.AddDays(1), true), result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(91)]
    [InlineData(1)]
    public async Task InvalidQuotationReturnsProblemDetails(int days)
    {
        using var client = _factory.CreateClient();
        using var response = await client.PostAsJsonAsync(new Uri("/quotations/status", UriKind.Relative),
            new { issuedAt = DateTimeOffset.MaxValue, validityDays = days }, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    private sealed record Status(DateTimeOffset ExpiresAt, bool IsExpired);
}
