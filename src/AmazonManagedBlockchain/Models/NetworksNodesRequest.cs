using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Extensions;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record NetworksNodesRequest
{
    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the operation. An idempotent operation completes no more than one time. This identifier is required only if you make a service request directly using an HTTP client. It is generated automatically if you use an Amazon Web Services SDK or the CLI.
    /// </summary>
    [JsonPropertyName("ClientRequestToken")]
    public required string ClientRequestToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the member that owns this node. Applies only to Hyperledger Fabric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberId")]
    public string? MemberId { get; init; }

    [JsonPropertyName("NodeConfiguration")]
    public required NodeConfiguration NodeConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tags to assign to the node. Each tag consists of a key and an optional value. You can specify multiple key-value pairs in a single request with an overall maximum of 50 tags allowed per resource. For more information about tags, see Tagging Resources in the Amazon Managed Blockchain Ethereum Developer Guide, or Tagging Resources in the Amazon Managed Blockchain Hyperledger Fabric Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworksNodesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && MemberId.ValueEquals(other.MemberId)
            && NodeConfiguration.ValueEquals(other.NodeConfiguration)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(MemberId);
        hash.AddValue(NodeConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
