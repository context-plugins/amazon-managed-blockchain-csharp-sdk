using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Operations;

/// <summary>
/// The inputs of the ListAssetContracts operation.
/// </summary>
public sealed record ListAssetContractsOperationRequest
{
    public ListAssetContractsRequest? Body { get; init; }
}
