using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetTokenBalance operation.
/// </summary>
public sealed record BatchGetTokenBalanceOperationRequest
{
    public BatchGetTokenBalanceRequest? Body { get; init; }
}
