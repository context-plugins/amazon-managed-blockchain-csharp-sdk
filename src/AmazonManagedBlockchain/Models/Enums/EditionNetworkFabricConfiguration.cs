using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The edition of Amazon Managed Blockchain that the network uses. For more information, see Amazon Managed Blockchain Pricing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EditionNetworkFabricConfiguration>))]
public sealed class EditionNetworkFabricConfiguration : OpenStringEnum<EditionNetworkFabricConfiguration>
{
    private EditionNetworkFabricConfiguration(string value) : base(value)
    {
    }

    public static readonly EditionNetworkFabricConfiguration Starter = new("STARTER");

    public static readonly EditionNetworkFabricConfiguration Standard = new("STANDARD");

    public TResult Match<TResult>(Func<TResult> onStarter, Func<TResult> onStandard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Starter => onStarter(),
            _ when this == Standard => onStandard(),
            _ => otherwise(Value)
        };

    public void Match(Action onStarter, Action onStandard, Action<string> otherwise)
    {
        if (this == Starter) onStarter();
        else if (this == Standard) onStandard();
        else otherwise(Value);
    }
}
