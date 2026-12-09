using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The status of the invitation: PENDING - The invitee hasn't created a member to join the network, and the invitation hasn't yet expired. ACCEPTING - The invitee has begun creating a member, and creation hasn't yet completed. ACCEPTED - The invitee created a member and joined the network using the InvitationID. REJECTED - The invitee rejected the invitation. EXPIRED - The invitee neither created a member nor rejected the invitation before the ExpirationDate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonManagedBlockchainInvitationsApi>))]
public sealed class StatusAmazonManagedBlockchainInvitationsApi : OpenStringEnum<StatusAmazonManagedBlockchainInvitationsApi>
{
    private StatusAmazonManagedBlockchainInvitationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonManagedBlockchainInvitationsApi Pending = new("PENDING");

    public static readonly StatusAmazonManagedBlockchainInvitationsApi Accepted = new("ACCEPTED");

    public static readonly StatusAmazonManagedBlockchainInvitationsApi Accepting = new("ACCEPTING");

    public static readonly StatusAmazonManagedBlockchainInvitationsApi Rejected = new("REJECTED");

    public static readonly StatusAmazonManagedBlockchainInvitationsApi Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAccepted,
        Func<TResult> onAccepting,
        Func<TResult> onRejected,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Accepted => onAccepted(),
            _ when this == Accepting => onAccepting(),
            _ when this == Rejected => onRejected(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAccepted,
        Action onAccepting,
        Action onRejected,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Accepted) onAccepted();
        else if (this == Accepting) onAccepting();
        else if (this == Rejected) onRejected();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
