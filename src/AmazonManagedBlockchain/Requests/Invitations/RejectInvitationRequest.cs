namespace AmazonManagedBlockchain.Requests.Invitations;

/// <summary>
/// The inputs of the RejectInvitation operation.
/// </summary>
public sealed record RejectInvitationRequest
{
    /// <summary>
    /// The unique identifier of the invitation to reject.
    /// </summary>
    public required string InvitationId { get; init; }
}
