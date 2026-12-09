namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the DeleteMember operation.
/// </summary>
public sealed record DeleteMemberRequest
{
    /// <summary>
    /// The unique identifier of the network from which the member is removed.
    /// </summary>
    public required string NetworkId { get; init; }

    /// <summary>
    /// The unique identifier of the member to remove.
    /// </summary>
    public required string MemberId { get; init; }
}
