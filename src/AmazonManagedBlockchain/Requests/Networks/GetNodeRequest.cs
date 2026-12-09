namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the GetNode operation.
/// </summary>
public sealed record GetNodeRequest
{
    /// <summary>
    /// The unique identifier of the network that the node is on.
    /// </summary>
    public required string NetworkId { get; init; }

    /// <summary>
    /// The unique identifier of the node.
    /// </summary>
    public required string NodeId { get; init; }

    /// <summary>
    /// The unique identifier of the member that owns the node. Applies only to Hyperledger Fabric and is required for Hyperledger Fabric.
    /// </summary>
    public string? MemberId { get; init; }
}
