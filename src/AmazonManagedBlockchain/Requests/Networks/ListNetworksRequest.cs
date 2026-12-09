using AmazonManagedBlockchain.Models.Enums;

namespace AmazonManagedBlockchain.Requests.Networks;

/// <summary>
/// The inputs of the ListNetworks operation.
/// </summary>
public sealed record ListNetworksRequest
{
    /// <summary>
    /// The name of the network.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// An optional framework specifier. If provided, only networks of this framework type are listed.
    /// </summary>
    public FrameworkListNetworks? Framework { get; init; }

    /// <summary>
    /// An optional status specifier. If provided, only networks currently in this status are listed. Applies only to Hyperledger Fabric.
    /// </summary>
    public StatusListNetworks? Status { get; init; }

    /// <summary>
    /// The maximum number of networks to list.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token that indicates the next set of results to retrieve.
    /// </summary>
    public string? NextToken { get; init; }
}
