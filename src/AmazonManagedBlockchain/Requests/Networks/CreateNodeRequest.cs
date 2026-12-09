using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the CreateNode operation.
/// </summary>
public sealed record CreateNodeRequest
{
    /// <summary>
    /// The unique identifier of the network for the node. Ethereum public networks have the following NetworkIds: n-ethereum-mainnet
    /// </summary>
    public required string NetworkId { get; init; }

    public NetworksNodesRequest? Body { get; init; }
}
