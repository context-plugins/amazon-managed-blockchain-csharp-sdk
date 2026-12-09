namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the ListProposals operation.
/// </summary>
public sealed record ListProposalsRequest
{
    /// <summary>
    /// The unique identifier of the network.
    /// </summary>
    public required string NetworkId { get; init; }

    /// <summary>
    /// The maximum number of proposals to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token that indicates the next set of results to retrieve.
    /// </summary>
    public string? NextToken { get; init; }
}
