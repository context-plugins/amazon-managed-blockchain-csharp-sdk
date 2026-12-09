using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Extensions;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record BatchGetTokenBalanceRequest
{
    /// <summary>
    /// An array of BatchGetTokenBalanceInputItem objects whose balance is being requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("getTokenBalanceInputs")]
    public IReadOnlyList<BatchGetTokenBalanceInputItem>? GetTokenBalanceInputs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetTokenBalanceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GetTokenBalanceInputs.ValueEquals(other.GetTokenBalanceInputs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GetTokenBalanceInputs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
