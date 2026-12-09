using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Operations;

/// <summary>
/// The inputs of the GetAssetContract operation.
/// </summary>
public sealed record GetAssetContractOperationRequest
{
    public GetAssetContractRequest? Body { get; init; }
}
