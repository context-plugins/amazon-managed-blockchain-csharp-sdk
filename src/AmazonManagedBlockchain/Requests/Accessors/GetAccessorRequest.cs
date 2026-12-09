namespace AmazonManagedBlockchain.Requests.Accessors;

/// <summary>
/// The inputs of the GetAccessor operation.
/// </summary>
public sealed record GetAccessorRequest
{
    /// <summary>
    /// The unique identifier of the accessor.
    /// </summary>
    public required string AccessorId { get; init; }
}
