using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the CreateMember operation.
/// </summary>
public sealed record CreateMemberRequest
{
    /// <summary>
    /// The unique identifier of the network in which the member is created.
    /// </summary>
    public required string NetworkId { get; init; }

    public NetworksMembersRequest? Body { get; init; }
}
