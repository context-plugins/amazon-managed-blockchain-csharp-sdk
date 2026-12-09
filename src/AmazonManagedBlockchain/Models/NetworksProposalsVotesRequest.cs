using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;
using AmazonManagedBlockchain.Models.Enums;

namespace AmazonManagedBlockchain.Models;

public record NetworksProposalsVotesRequest
{
    /// <summary>
    /// The unique identifier of the member casting the vote.
    /// </summary>
    [JsonPropertyName("VoterMemberId")]
    public required string VoterMemberId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value of the vote.
    /// </summary>
    [JsonPropertyName("Vote")]
    public required VoteNetworksProposalsVotesRequest Vote
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
