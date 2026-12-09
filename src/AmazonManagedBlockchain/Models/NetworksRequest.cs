using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Extensions;
using AmazonManagedBlockchain.Core.Models;
using AmazonManagedBlockchain.Models.Enums;

namespace AmazonManagedBlockchain.Models;

public record NetworksRequest
{
    /// <summary>
    /// This is a unique, case-sensitive identifier that you provide to ensure the idempotency of the operation. An idempotent operation completes no more than once. This identifier is required only if you make a service request directly using an HTTP client. It is generated automatically if you use an Amazon Web Services SDK or the Amazon Web Services CLI.
    /// </summary>
    [JsonPropertyName("ClientRequestToken")]
    public required string ClientRequestToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the network.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional description for the network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The blockchain framework that the network uses.
    /// </summary>
    [JsonPropertyName("Framework")]
    public required Framework Framework
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the blockchain framework that the network uses.
    /// </summary>
    [JsonPropertyName("FrameworkVersion")]
    public required string FrameworkVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FrameworkConfiguration")]
    public NetworkFrameworkConfiguration? FrameworkConfiguration { get; init; }

    [JsonPropertyName("VotingPolicy")]
    public required VotingPolicy VotingPolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("MemberConfiguration")]
    public required MemberConfiguration MemberConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tags to assign to the network. Each tag consists of a key and an optional value. You can specify multiple key-value pairs in a single request with an overall maximum of 50 tags allowed per resource. For more information about tags, see Tagging Resources in the Amazon Managed Blockchain Ethereum Developer Guide, or Tagging Resources in the Amazon Managed Blockchain Hyperledger Fabric Developer Guide.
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

    public virtual bool Equals(NetworksRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Framework.ValueEquals(other.Framework)
            && FrameworkVersion.ValueEquals(other.FrameworkVersion)
            && FrameworkConfiguration.ValueEquals(other.FrameworkConfiguration)
            && VotingPolicy.ValueEquals(other.VotingPolicy)
            && MemberConfiguration.ValueEquals(other.MemberConfiguration)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Framework);
        hash.AddValue(FrameworkVersion);
        hash.AddValue(FrameworkConfiguration);
        hash.AddValue(VotingPolicy);
        hash.AddValue(MemberConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
