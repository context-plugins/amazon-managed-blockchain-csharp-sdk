using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the CreateProposal operation.
/// </summary>
public sealed record CreateProposalRequest
{
    /// <summary>
    /// The unique identifier of the network for which the proposal is made.
    /// </summary>
    public required string NetworkId { get; init; }

    public NetworksProposalsRequest? Body { get; init; }
}
