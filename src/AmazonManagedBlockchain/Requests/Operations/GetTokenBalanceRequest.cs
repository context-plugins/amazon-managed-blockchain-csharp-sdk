using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Operations;

/// <summary>
/// The inputs of the GetTokenBalance operation.
/// </summary>
public sealed record GetTokenBalanceRequest
{
    public BatchGetTokenBalanceInputItem? Body { get; init; }
}
