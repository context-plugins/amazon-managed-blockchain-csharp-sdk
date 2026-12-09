namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the ListProposalVotes operation.
/// </summary>
public sealed record ListProposalVotesRequest
{
    /// <summary>
    /// The unique identifier of the network.
    /// </summary>
    public required string NetworkId { get; init; }

    /// <summary>
    /// The unique identifier of the proposal.
    /// </summary>
    public required string ProposalId { get; init; }

    /// <summary>
    /// The maximum number of votes to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token that indicates the next set of results to retrieve.
    /// </summary>
    public string? NextToken { get; init; }
}
