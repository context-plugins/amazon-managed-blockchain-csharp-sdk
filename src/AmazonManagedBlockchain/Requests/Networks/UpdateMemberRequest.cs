using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the UpdateMember operation.
/// </summary>
public sealed record UpdateMemberRequest
{
    /// <summary>
    /// The unique identifier of the Managed Blockchain network to which the member belongs.
    /// </summary>
    public required string NetworkId { get; init; }

    /// <summary>
    /// The unique identifier of the member.
    /// </summary>
    public required string MemberId { get; init; }

    public NetworksMembersRequestUpdateMember? Body { get; init; }
}
