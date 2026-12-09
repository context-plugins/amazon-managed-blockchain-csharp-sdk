namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the GetMember operation.
/// </summary>
public sealed record GetMemberRequest
{
    /// <summary>
    /// The unique identifier of the network to which the member belongs.
    /// </summary>
    public required string NetworkId { get; init; }

    /// <summary>
    /// The unique identifier of the member.
    /// </summary>
    public required string MemberId { get; init; }
}
