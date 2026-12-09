using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record TimeFilter
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("from")]
    public BlockchainInstant? From { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("to")]
    public BlockchainInstant? To { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
