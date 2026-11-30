using EuroBridge.Gateway.Contract.Models.Result;
using EuroBridge.Gateway.Interfaces.Tokens;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EuroBridge.Gateway.Api.Controllers;

/// <summary>The ERC-20 tokens the gateway supports.</summary>
[ApiController]
[Route("api/v1/tokens")]
public sealed class TokensController(ITokenService tokenService, ILogger<TokensController> logger) : ControllerBase
{
    /// <summary>Lists the supported tokens.</summary>
    /// <returns>The tokens with their contract addresses and decimals.</returns>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<IReadOnlyList<TokenResult>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<TokenResult>> GetTokens()
    {
        logger.LogInformation("Listing supported tokens");
        return Ok(tokenService.GetTokens());
    }
}
