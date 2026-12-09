using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Extensions;
using AmazonManagedBlockchain.Core.Models;
using AmazonManagedBlockchain.Models.Enums;

namespace AmazonManagedBlockchain.Models;

public record Network
{
    /// <summary>
    /// The unique identifier of the network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Attributes of the blockchain framework for the network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The blockchain framework that the network uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Framework")]
    public Framework? Framework { get; init; }

    /// <summary>
    /// The version of the blockchain framework that the network uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FrameworkVersion")]
    public string? FrameworkVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FrameworkAttributes")]
    public NetworkFrameworkAttributes? FrameworkAttributes { get; init; }

    /// <summary>
    /// The VPC endpoint service name of the VPC endpoint service of the network. Members use the VPC endpoint service name to create a VPC endpoint to access network resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointServiceName")]
    public string? VpcEndpointServiceName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VotingPolicy")]
    public VotingPolicy? VotingPolicy { get; init; }

    /// <summary>
    /// The current status of the network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusWithoutUpdating? Status { get; init; }

    /// <summary>
    /// The date and time that the network was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// Tags assigned to the network. Each tag consists of a key and optional value. For more information about tags, see Tagging Resources in the Amazon Managed Blockchain Ethereum Developer Guide, or Tagging Resources in the Amazon Managed Blockchain Hyperledger Fabric Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the network. For more information about ARNs and their format, see Amazon Resource Names (ARNs) in the Amazon Web Services General Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Network? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Framework.ValueEquals(other.Framework)
            && FrameworkVersion.ValueEquals(other.FrameworkVersion)
            && FrameworkAttributes.ValueEquals(other.FrameworkAttributes)
            && VpcEndpointServiceName.ValueEquals(other.VpcEndpointServiceName)
            && VotingPolicy.ValueEquals(other.VotingPolicy)
            && Status.ValueEquals(other.Status)
            && CreationDate.ValueEquals(other.CreationDate)
            && Tags.ValueEquals(other.Tags)
            && Arn.ValueEquals(other.Arn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Framework);
        hash.AddValue(FrameworkVersion);
        hash.AddValue(FrameworkAttributes);
        hash.AddValue(VpcEndpointServiceName);
        hash.AddValue(VotingPolicy);
        hash.AddValue(Status);
        hash.AddValue(CreationDate);
        hash.AddValue(Tags);
        hash.AddValue(Arn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
