using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The type of the accessor. Currently accessor type is restricted to BILLING_TOKEN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAccessorSummary>))]
public sealed class TypeAccessorSummary : OpenStringEnum<TypeAccessorSummary>
{
    private TypeAccessorSummary(string value) : base(value)
    {
    }

    public static readonly TypeAccessorSummary BillingToken = new("BILLING_TOKEN");

    public TResult Match<TResult>(Func<TResult> onBillingToken, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BillingToken => onBillingToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onBillingToken, Action<string> otherwise)
    {
        if (this == BillingToken) onBillingToken();
        else otherwise(Value);
    }
}
