using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Operations;

/// <summary>
/// The inputs of the ListTransactions operation.
/// </summary>
public sealed record ListTransactionsOperationRequest
{
    public ListTransactionsRequest? Body { get; init; }
}
