using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the CreateNetwork operation.
/// </summary>
public sealed record CreateNetworkRequest
{
    public NetworksRequest? Body { get; init; }
}
