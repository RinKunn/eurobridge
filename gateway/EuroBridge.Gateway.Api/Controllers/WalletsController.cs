using EuroBridge.Gateway.Contract.Models.Result;
using EuroBridge.Gateway.Interfaces.Wallets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EuroBridge.Gateway.Api.Controllers;

/// <summary>The gateway's own wallets.</summary>
[ApiController]
[Route("api/v1")]
public sealed class WalletsController(IWalletService walletService, ILogger<WalletsController> logger) : ControllerBase
{
    /// <summary>Returns the hot wallet that transfers are sent from. Fund it with Sepolia ETH (for gas) and tokens.</summary>
    /// <returns>The hot wallet address.</returns>
    [HttpGet("hot-wallet")]
    [AllowAnonymous]
    [ProducesResponseType<HotWalletResult>(StatusCodes.Status200OK)]
    public ActionResult<HotWalletResult> GetHotWallet()
    {
        logger.LogInformation("Reading hot wallet address");
        return Ok(walletService.GetHotWallet());
    }
}
