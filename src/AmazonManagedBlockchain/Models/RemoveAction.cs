using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record RemoveAction
{
    /// <summary>
    /// The unique identifier of the member to remove.
    /// </summary>
    [JsonPropertyName("MemberId")]
    public required string MemberId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
