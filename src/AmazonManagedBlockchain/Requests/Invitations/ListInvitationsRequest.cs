namespace AmazonManagedBlockchain.Requests.Invitations;

/// <summary>
/// The inputs of the ListInvitations operation.
/// </summary>
public sealed record ListInvitationsRequest
{
    /// <summary>
    /// The maximum number of invitations to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token that indicates the next set of results to retrieve.
    /// </summary>
    public string? NextToken { get; init; }
}
