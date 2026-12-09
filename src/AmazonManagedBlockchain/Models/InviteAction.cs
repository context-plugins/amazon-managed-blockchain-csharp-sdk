using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record InviteAction
{
    /// <summary>
    /// The Amazon Web Services account ID to invite.
    /// </summary>
    [JsonPropertyName("Principal")]
    public required string Principal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
