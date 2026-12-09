namespace AmazonManagedBlockchain.Requests.Accessors;

/// <summary>
/// The inputs of the DeleteAccessor operation.
/// </summary>
public sealed record DeleteAccessorRequest
{
    /// <summary>
    /// The unique identifier of the accessor.
    /// </summary>
    public required string AccessorId { get; init; }
}
