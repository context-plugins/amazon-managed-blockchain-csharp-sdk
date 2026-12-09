using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The blockchain framework that the network uses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Framework>))]
public sealed class Framework : OpenStringEnum<Framework>
{
    private Framework(string value) : base(value)
    {
    }

    public static readonly Framework HyperledgerFabric = new("HYPERLEDGER_FABRIC");

    public static readonly Framework Ethereum = new("ETHEREUM");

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
