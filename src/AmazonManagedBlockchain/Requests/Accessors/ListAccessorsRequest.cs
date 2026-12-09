using AmazonManagedBlockchain.Models.Enums;

namespace AmazonManagedBlockchain.Requests.Accessors;

/// <summary>
/// The inputs of the ListAccessors operation.
/// </summary>
public sealed record ListAccessorsRequest
{
    /// <summary>
    /// The maximum number of accessors to list.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token that indicates the next set of results to retrieve.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The blockchain network that the Accessor token is created for. Use the value ETHEREUM_MAINNET_AND_GOERLI for all existing Accessors tokens that were created before the networkType property was introduced.
    /// </summary>
    public NetworkTypeListAccessors? NetworkType { get; init; }
}
