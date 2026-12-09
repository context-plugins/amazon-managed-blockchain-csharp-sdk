using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// Determines whether the vote percentage must be greater than the ThresholdPercentage or must be greater than or equal to the ThresholdPercentage to be approved.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThresholdComparator>))]
public sealed class ThresholdComparator : OpenStringEnum<ThresholdComparator>
{
    private ThresholdComparator(string value) : base(value)
    {
    }

    public static readonly ThresholdComparator GreaterThan = new("GREATER_THAN");

    public static readonly ThresholdComparator GreaterThanOrEqualTo = new("GREATER_THAN_OR_EQUAL_TO");

    public TResult Match<TResult>(Func<TResult> onGreaterThan,
        Func<TResult> onGreaterThanOrEqualTo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == GreaterThanOrEqualTo => onGreaterThanOrEqualTo(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreaterThan, Action onGreaterThanOrEqualTo, Action<string> otherwise)
    {
        if (this == GreaterThan) onGreaterThan();
        else if (this == GreaterThanOrEqualTo) onGreaterThanOrEqualTo();
        else otherwise(Value);
    }
}
