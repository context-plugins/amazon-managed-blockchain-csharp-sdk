namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the GetNetwork operation.
/// </summary>
public sealed record GetNetworkRequest
{
    /// <summary>
    /// The unique identifier of the network to get information about.
    /// </summary>
    public required string NetworkId { get; init; }
}
