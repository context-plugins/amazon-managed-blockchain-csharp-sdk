using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Operations;

/// <summary>
/// The inputs of the GetTransaction operation.
/// </summary>
public sealed record GetTransactionOperationRequest
{
    public GetTransactionRequest? Body { get; init; }
}
