using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Operations;

/// <summary>
/// The inputs of the ListTokenBalances operation.
/// </summary>
public sealed record ListTokenBalancesOperationRequest
{
    public ListTokenBalancesRequest? Body { get; init; }
}
