using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The blockchain network that the accessor token is created for.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkTypeCreateAccessorOutput>))]
public sealed class NetworkTypeCreateAccessorOutput : OpenStringEnum<NetworkTypeCreateAccessorOutput>
{
    private NetworkTypeCreateAccessorOutput(string value) : base(value)
    {
    }

    public static readonly NetworkTypeCreateAccessorOutput EthereumGoerli = new("ETHEREUM_GOERLI");

    public static readonly NetworkTypeCreateAccessorOutput EthereumMainnet = new("ETHEREUM_MAINNET");

    public static readonly NetworkTypeCreateAccessorOutput EthereumMainnetAndGoerli = new(
        "ETHEREUM_MAINNET_AND_GOERLI");

    public static readonly NetworkTypeCreateAccessorOutput PolygonMainnet = new("POLYGON_MAINNET");

    public static readonly NetworkTypeCreateAccessorOutput PolygonMumbai = new("POLYGON_MUMBAI");

    public TResult Match<TResult>(Func<TResult> onEthereumGoerli,
        Func<TResult> onEthereumMainnet,
        Func<TResult> onEthereumMainnetAndGoerli,
        Func<TResult> onPolygonMainnet,
        Func<TResult> onPolygonMumbai,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EthereumGoerli => onEthereumGoerli(),
            _ when this == EthereumMainnet => onEthereumMainnet(),
            _ when this == EthereumMainnetAndGoerli => onEthereumMainnetAndGoerli(),
            _ when this == PolygonMainnet => onPolygonMainnet(),
            _ when this == PolygonMumbai => onPolygonMumbai(),
            _ => otherwise(Value)
        };

    public void Match(Action onEthereumGoerli,
        Action onEthereumMainnet,
        Action onEthereumMainnetAndGoerli,
        Action onPolygonMainnet,
        Action onPolygonMumbai,
        Action<string> otherwise)
    {
        if (this == EthereumGoerli) onEthereumGoerli();
        else if (this == EthereumMainnet) onEthereumMainnet();
        else if (this == EthereumMainnetAndGoerli) onEthereumMainnetAndGoerli();
        else if (this == PolygonMainnet) onPolygonMainnet();
        else if (this == PolygonMumbai) onPolygonMumbai();
        else otherwise(Value);
    }
}
