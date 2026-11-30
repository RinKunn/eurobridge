using System.Net;
using System.Net.Http.Json;
using EuroBridge.Gateway.Interfaces.Tokens;
using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Service.Exceptions;
using EuroBridge.Gateway.TestDataGenerator.Transfers;
using Microsoft.AspNetCore.Mvc;

namespace EuroBridge.Gateway.Api.Tests.ExceptionHandling;

public class GatewayExceptionHandlerTests(GatewayApiFactory factory) : IClassFixture<GatewayApiFactory>
{
    private static readonly Uri _eurcBalanceUri = new($"/api/v1/balances/EURC/{TransferBuilder.Recipient}", UriKind.Relative);

    public static TheoryData<Exception, HttpStatusCode> ExceptionsAndStatusCodes => new()
    {
        { new UnknownTokenException("XYZ"), HttpStatusCode.BadRequest },
        { new InvalidTransferException(new Dictionary<string, string[]> { ["Amount"] = ["too precise"] }), HttpStatusCode.BadRequest },
        { new IdempotencyKeyConflictException("key-1"), HttpStatusCode.Conflict },
        { new TransferInProgressException("key-1"), HttpStatusCode.Conflict },
        { new ChainUnavailableException(new HttpRequestException()), HttpStatusCode.FailedDependency },
        { new InvalidOperationException("unexpected"), HttpStatusCode.InternalServerError },
    };

    [Theory]
    [MemberData(nameof(ExceptionsAndStatusCodes))]
    public async Task Request_ReturnsProblemDetailsWithMappedStatus_WhenServiceThrows(Exception exception, HttpStatusCode expected)
    {
        // Arrange
        factory.EthereumProxy
            .Setup(proxy => proxy.GetBalanceAsync(It.IsAny<TokenInfo>(), It.IsAny<EthereumAddress>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync(_eurcBalanceUri, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(expected);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
        problem!.Status.Should().Be((int)expected);
    }
}
