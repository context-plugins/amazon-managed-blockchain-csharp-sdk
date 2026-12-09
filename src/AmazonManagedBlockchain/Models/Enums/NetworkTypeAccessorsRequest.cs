using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The blockchain network that the Accessor token is created for. Use the actual networkType value for the blockchain network that you are creating the Accessor token for. With the shut down of the Ethereum Goerli and Polygon Mumbai Testnet networks the following networkType values are no longer available for selection and use. ETHEREUM_MAINNET_AND_GOERLI ETHEREUM_GOERLI POLYGON_MUMBAI However, your existing Accessor tokens with these networkType values will remain unchanged.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkTypeAccessorsRequest>))]
public sealed class NetworkTypeAccessorsRequest : OpenStringEnum<NetworkTypeAccessorsRequest>
{
    private NetworkTypeAccessorsRequest(string value) : base(value)
    {
    }

    public static readonly NetworkTypeAccessorsRequest EthereumGoerli = new("ETHEREUM_GOERLI");

    public static readonly NetworkTypeAccessorsRequest EthereumMainnet = new("ETHEREUM_MAINNET");

    public static readonly NetworkTypeAccessorsRequest EthereumMainnetAndGoerli = new("ETHEREUM_MAINNET_AND_GOERLI");

    public static readonly NetworkTypeAccessorsRequest PolygonMainnet = new("POLYGON_MAINNET");

    public static readonly NetworkTypeAccessorsRequest PolygonMumbai = new("POLYGON_MUMBAI");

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
