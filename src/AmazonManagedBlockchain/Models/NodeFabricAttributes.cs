using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record NodeFabricAttributes
{
    /// <summary>
    /// The endpoint that identifies the peer node for all services except peer channel-based event services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerEndpoint")]
    public string? PeerEndpoint { get; init; }

    /// <summary>
    /// The endpoint that identifies the peer node for peer channel-based event services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerEventEndpoint")]
    public string? PeerEventEndpoint { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
