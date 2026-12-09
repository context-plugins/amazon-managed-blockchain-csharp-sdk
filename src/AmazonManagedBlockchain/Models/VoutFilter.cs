using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record VoutFilter
{
    /// <summary>
    /// Specifies if the transaction output is spent or unspent.
    /// </summary>
    [JsonPropertyName("voutSpent")]
    public required bool VoutSpent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
