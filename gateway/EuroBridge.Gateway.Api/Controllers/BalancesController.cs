using EuroBridge.Gateway.Contract.Models.Result;
using EuroBridge.Gateway.Contract.Validators;
using EuroBridge.Gateway.Interfaces.Balances;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EuroBridge.Gateway.Api.Controllers;

/// <summary>Token balances read from the chain.</summary>
[ApiController]
[Route("api/v1/balances")]
public sealed class BalancesController(IBalanceService balanceService, ILogger<BalancesController> logger) : ControllerBase
{
    /// <summary>Reads the balance of an address in a supported token, at the latest block.</summary>
    /// <param name="symbol">Token symbol, for example <c>EURC</c>.</param>
    /// <param name="address">Address to read the balance of.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The balance in whole tokens.</returns>
    [HttpGet("{symbol}/{address}")]
    [AllowAnonymous]
    [ProducesResponseType<BalanceResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status424FailedDependency)]
    public async Task<ActionResult<BalanceResult>> GetBalanceAsync(
        string symbol,
        [EthereumAddress] string address,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Reading {Symbol} balance of {Address}", symbol, address);
        return Ok(await balanceService.GetBalanceAsync(symbol, address, cancellationToken));
    }
}
