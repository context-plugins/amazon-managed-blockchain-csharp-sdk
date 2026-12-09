using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Extensions;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record AddressIdentifierFilter
{
    /// <summary>
    /// The container for the recipient address of the transaction.
    /// </summary>
    [JsonPropertyName("transactionEventToAddress")]
    public required IReadOnlyList<string> TransactionEventToAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddressIdentifierFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransactionEventToAddress.ValueEquals(other.TransactionEventToAddress)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransactionEventToAddress);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
