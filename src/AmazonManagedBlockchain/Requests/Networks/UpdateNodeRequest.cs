using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the UpdateNode operation.
/// </summary>
public sealed record UpdateNodeRequest
{
    /// <summary>
    /// The unique identifier of the network that the node is on.
    /// </summary>
    public required string NetworkId { get; init; }

    /// <summary>
    /// The unique identifier of the node.
    /// </summary>
    public required string NodeId { get; init; }

    public NetworksNodesRequestUpdateNode? Body { get; init; }
}
