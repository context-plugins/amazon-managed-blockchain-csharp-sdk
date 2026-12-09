using System.Collections.Generic;

namespace AmazonManagedBlockchain.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource. For more information about ARNs and their format, see Amazon Resource Names (ARNs) in the Amazon Web Services General Reference.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The tag keys.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
