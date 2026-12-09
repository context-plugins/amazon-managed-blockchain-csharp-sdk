using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Operations;

/// <summary>
/// The inputs of the ListFilteredTransactionEvents operation.
/// </summary>
public sealed record ListFilteredTransactionEventsOperationRequest
{
    public ListFilteredTransactionEventsRequest? Body { get; init; }
}
