namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the GetProposal operation.
/// </summary>
public sealed record GetProposalRequest
{
    /// <summary>
    /// The unique identifier of the network for which the proposal is made.
    /// </summary>
    public required string NetworkId { get; init; }

    /// <summary>
    /// The unique identifier of the proposal.
    /// </summary>
    public required string ProposalId { get; init; }
}
