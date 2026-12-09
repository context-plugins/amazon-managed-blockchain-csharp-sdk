using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Extensions;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record BatchGetTokenBalanceOutput
{
    /// <summary>
    /// An array of BatchGetTokenBalanceOutputItem objects returned by the response.
    /// </summary>
    [JsonPropertyName("tokenBalances")]
    public required IReadOnlyList<BatchGetTokenBalanceOutputItem> TokenBalances
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of BatchGetTokenBalanceErrorItem objects returned from the request.
    /// </summary>
    [JsonPropertyName("errors")]
    public required IReadOnlyList<BatchGetTokenBalanceErrorItem> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetTokenBalanceOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TokenBalances.ValueEquals(other.TokenBalances)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TokenBalances);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
