using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record NetworkEthereumAttributes
{
    /// <summary>
    /// The Ethereum CHAIN_ID associated with the Ethereum network. Chain IDs are as follows: mainnet = 1
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChainId")]
    public string? ChainId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
