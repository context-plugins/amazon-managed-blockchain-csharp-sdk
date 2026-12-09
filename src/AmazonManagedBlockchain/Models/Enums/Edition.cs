using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The edition of Amazon Managed Blockchain that Hyperledger Fabric uses. For more information, see Amazon Managed Blockchain Pricing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Edition>))]
public sealed class Edition : OpenStringEnum<Edition>
{
    private Edition(string value) : base(value)
    {
    }

    public static readonly Edition Starter = new("STARTER");

    public static readonly Edition Standard = new("STANDARD");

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
