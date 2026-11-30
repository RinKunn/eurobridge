using System.ComponentModel.DataAnnotations;
using EuroBridge.Gateway.Contract.Models.Request;
using EuroBridge.Gateway.Contract.Models.Result;
using EuroBridge.Gateway.Contract.Validators;
using EuroBridge.Gateway.Interfaces.Transfers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EuroBridge.Gateway.Api.Controllers;

/// <summary>Sends ERC-20 transfers from the hot wallet and reports their chain state.</summary>
[ApiController]
[Route("api/v1/transfers")]
public sealed class TransfersController(ITransferService transferService, ILogger<TransfersController> logger) : ControllerBase
{
    private const string _getTransferStatusRoute = "GetTransferStatus";

    /// <summary>
    /// Broadcasts a transfer. Repeating the request with the same Idempotency-Key and payload returns the first
    /// transfer (200) without broadcasting again; the same key with a different payload is a 409.
    /// </summary>
    /// <param name="idempotencyKey">Client-chosen key, unique per transfer.</param>
    /// <param name="request">Token, recipient and amount.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The broadcast transfer: 202 when new, 200 when replayed.</returns>
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType<TransferResult>(StatusCodes.Status202Accepted)]
    [ProducesResponseType<TransferResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status424FailedDependency)]
    public async Task<ActionResult<TransferResult>> SubmitTransferAsync(
        [FromHeader(Name = "Idempotency-Key")][Required][StringLength(128, MinimumLength = 1)] string idempotencyKey,
        [FromBody] TransferRequest request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Transfer of {Amount} {Symbol} to {To} requested with Idempotency-Key {IdempotencyKey}",
            request.Amount,
            request.Symbol,
            request.To,
            idempotencyKey);
        var result = await transferService.SubmitAsync(idempotencyKey, request, cancellationToken);
        return result.Outcome == SubmitOutcome.Created
            ? AcceptedAtRoute(_getTransferStatusRoute, new { txHash = result.Transfer.TxHash }, result.Transfer)
            : Ok(result.Transfer);
    }

    /// <summary>
    /// Reads the chain state of a transaction: Pending, Included, Finalized or Failed. Only Finalized transfers may
    /// be booked.
    /// </summary>
    /// <param name="txHash">Transaction hash.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The state, plus the transfer record when this gateway sent it.</returns>
    [HttpGet("{txHash}", Name = _getTransferStatusRoute)]
    [AllowAnonymous]
    [ProducesResponseType<TransferStatusResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status424FailedDependency)]
    public async Task<ActionResult<TransferStatusResult>> GetTransferStatusAsync(
        [TransactionHash] string txHash,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Reading status of transaction {TxHash}", txHash);
        return Ok(await transferService.GetStatusAsync(txHash, cancellationToken));
    }
}
