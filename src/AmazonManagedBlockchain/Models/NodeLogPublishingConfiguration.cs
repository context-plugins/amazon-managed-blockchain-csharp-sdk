using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record NodeLogPublishingConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fabric")]
    public NodeFabricLogPublishingConfiguration? Fabric { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
