using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;
using AmazonManagedBlockchain.Models.Enums;

namespace AmazonManagedBlockchain.Models;

public record NetworkFabricAttributes
{
    /// <summary>
    /// The endpoint of the ordering service for the network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderingServiceEndpoint")]
    public string? OrderingServiceEndpoint { get; init; }

    /// <summary>
    /// The edition of Amazon Managed Blockchain that Hyperledger Fabric uses. For more information, see Amazon Managed Blockchain Pricing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Edition")]
    public Edition? Edition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
