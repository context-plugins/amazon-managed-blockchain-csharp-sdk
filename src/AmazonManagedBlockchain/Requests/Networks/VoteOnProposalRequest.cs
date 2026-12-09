using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the VoteOnProposal operation.
/// </summary>
public sealed record VoteOnProposalRequest
{
    /// <summary>
    /// The unique identifier of the network.
    /// </summary>
    public required string NetworkId { get; init; }

    /// <summary>
    /// The unique identifier of the proposal.
    /// </summary>
    public required string ProposalId { get; init; }

    public NetworksProposalsVotesRequest? Body { get; init; }
}
