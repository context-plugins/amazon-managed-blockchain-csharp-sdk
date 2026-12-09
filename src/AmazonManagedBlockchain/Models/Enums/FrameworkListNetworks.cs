using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FrameworkListNetworks>))]
public sealed class FrameworkListNetworks : OpenStringEnum<FrameworkListNetworks>
{
    private FrameworkListNetworks(string value) : base(value)
    {
    }

    public static readonly FrameworkListNetworks HyperledgerFabric = new("HYPERLEDGER_FABRIC");

    public static readonly FrameworkListNetworks Ethereum = new("ETHEREUM");

    public TResult Match<TResult>(Func<TResult> onHyperledgerFabric,
        Func<TResult> onEthereum,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HyperledgerFabric => onHyperledgerFabric(),
            _ when this == Ethereum => onEthereum(),
            _ => otherwise(Value)
        };

    public void Match(Action onHyperledgerFabric, Action onEthereum, Action<string> otherwise)
    {
        if (this == HyperledgerFabric) onHyperledgerFabric();
        else if (this == Ethereum) onEthereum();
        else otherwise(Value);
    }
}
