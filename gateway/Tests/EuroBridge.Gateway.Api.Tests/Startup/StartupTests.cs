using System.Net;
using Microsoft.OpenApi;

namespace EuroBridge.Gateway.Api.Tests.Startup;

public class StartupTests(GatewayApiFactory factory) : IClassFixture<GatewayApiFactory>
{
    [Fact]
    public async Task Health_Returns200_WhenApplicationStarts()
    {
        // Arrange
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync(new Uri("/health", UriKind.Relative), TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task OpenApiDocument_IsValidAndListsEveryEndpoint_WhenRequested()
    {
        // Arrange
        using var client = factory.CreateClient();

        // Act
        await using var stream = await client.GetStreamAsync(new Uri("/openapi/v1.json", UriKind.Relative), TestContext.Current.CancellationToken);
        var result = await OpenApiDocument.LoadAsync(stream, cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        result.Diagnostic!.Errors.Should().BeEmpty();
        result.Document!.Paths.Keys.Should().BeEquivalentTo(
            "/api/v1/tokens",
            "/api/v1/hot-wallet",
            "/api/v1/balances/{symbol}/{address}",
            "/api/v1/transfers",
            "/api/v1/transfers/{txHash}");
    }
}
