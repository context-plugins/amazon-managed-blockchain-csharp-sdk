using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Extensions;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record ProposalActions
{
    /// <summary>
    /// The actions to perform for an APPROVED proposal to invite an Amazon Web Services account to create a member and join the network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Invitations")]
    public IReadOnlyList<InviteAction>? Invitations { get; init; }

    /// <summary>
    /// The actions to perform for an APPROVED proposal to remove a member from the network, which deletes the member and all associated member resources from the network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Removals")]
    public IReadOnlyList<RemoveAction>? Removals { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProposalActions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Invitations.ValueEquals(other.Invitations)
            && Removals.ValueEquals(other.Removals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Invitations);
        hash.AddValue(Removals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
