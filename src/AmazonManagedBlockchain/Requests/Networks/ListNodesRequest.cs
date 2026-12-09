using AmazonManagedBlockchain.Models.Enums;

namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the ListNodes operation.
/// </summary>
public sealed record ListNodesRequest
{
    /// <summary>
    /// The unique identifier of the network for which to list nodes.
    /// </summary>
    public required string NetworkId { get; init; }

    /// <summary>
    /// The unique identifier of the member who owns the nodes to list. Applies only to Hyperledger Fabric and is required for Hyperledger Fabric.
    /// </summary>
    public string? MemberId { get; init; }

    /// <summary>
    /// An optional status specifier. If provided, only nodes currently in this status are listed.
    /// </summary>
    public StatusListNodes? Status { get; init; }

    /// <summary>
    /// The maximum number of nodes to list.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token that indicates the next set of results to retrieve.
    /// </summary>
    public string? NextToken { get; init; }
}
