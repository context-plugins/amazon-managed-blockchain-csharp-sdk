using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Requests.Accessors;

/// <summary>
/// The inputs of the CreateAccessor operation.
/// </summary>
public sealed record CreateAccessorRequest
{
    public AccessorsRequest? Body { get; init; }
}
