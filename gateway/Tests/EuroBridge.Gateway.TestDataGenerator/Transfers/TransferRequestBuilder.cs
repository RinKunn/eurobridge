using EuroBridge.Gateway.Contract.Models.Request;

namespace EuroBridge.Gateway.TestDataGenerator.Transfers;

public sealed class TransferRequestBuilder
{
    private string _symbol = "EURC";
    private string _to = TransferBuilder.Recipient;
    private decimal _amount = 10m;

    public TransferRequestBuilder WithSymbol(string symbol)
    {
        _symbol = symbol;
        return this;
    }

    public TransferRequestBuilder WithTo(string to)
    {
        _to = to;
        return this;
    }

    public TransferRequestBuilder WithAmount(decimal amount)
    {
        _amount = amount;
        return this;
    }

    public TransferRequest Build() => new() { Symbol = _symbol, To = _to, Amount = _amount };
}
