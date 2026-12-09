using AmazonManagedBlockchain.Models.Enums;

namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the ListMembers operation.
/// </summary>
public sealed record ListMembersRequest
{
    /// <summary>
    /// The unique identifier of the network for which to list members.
    /// </summary>
    public required string NetworkId { get; init; }

    /// <summary>
    /// The optional name of the member to list.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// An optional status specifier. If provided, only members currently in this status are listed.
    /// </summary>
    public StatusListMembers? Status { get; init; }

    /// <summary>
    /// An optional Boolean value. If provided, the request is limited either to members that the current Amazon Web Services account owns (true) or that other Amazon Web Services accountsn own (false). If omitted, all members are listed.
    /// </summary>
    public bool? IsOwned { get; init; }

    /// <summary>
    /// The maximum number of members to return in the request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token that indicates the next set of results to retrieve.
    /// </summary>
    public string? NextToken { get; init; }
}
