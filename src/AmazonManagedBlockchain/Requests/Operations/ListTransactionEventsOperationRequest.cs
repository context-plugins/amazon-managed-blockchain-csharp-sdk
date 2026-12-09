using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Operations;

/// <summary>
/// The inputs of the ListTransactionEvents operation.
/// </summary>
public sealed record ListTransactionEventsOperationRequest
{
    public ListTransactionEventsRequest? Body { get; init; }
}
