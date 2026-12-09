namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the DeleteNode operation.
/// </summary>
public sealed record DeleteNodeRequest
{
    /// <summary>
    /// The unique identifier of the network that the node is on. Ethereum public networks have the following NetworkIds: n-ethereum-mainnet
    /// </summary>
    public required string NetworkId { get; init; }

    /// <summary>
    /// The unique identifier of the node.
    /// </summary>
    public required string NodeId { get; init; }

    /// <summary>
    /// The unique identifier of the member that owns this node. Applies only to Hyperledger Fabric and is required for Hyperledger Fabric.
    /// </summary>
    public string? MemberId { get; init; }
}
