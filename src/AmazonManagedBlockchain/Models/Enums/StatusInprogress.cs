using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The status of the proposal. Values are as follows: IN_PROGRESS - The proposal is active and open for member voting. APPROVED - The proposal was approved with sufficient YES votes among members according to the VotingPolicy specified for the Network. The specified proposal actions are carried out. REJECTED - The proposal was rejected with insufficient YES votes among members according to the VotingPolicy specified for the Network. The specified ProposalActions aren't carried out. EXPIRED - Members didn't cast the number of votes required to determine the proposal outcome before the proposal exp
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInprogress>))]
public sealed class StatusInprogress : OpenStringEnum<StatusInprogress>
{
    private StatusInprogress(string value) : base(value)
    {
    }

    public static readonly StatusInprogress InProgress = new("IN_PROGRESS");

    public static readonly StatusInprogress Approved = new("APPROVED");

    public static readonly StatusInprogress Rejected = new("REJECTED");

    public static readonly StatusInprogress Expired = new("EXPIRED");

    public static readonly StatusInprogress ActionFailed = new("ACTION_FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<TResult> onExpired,
        Func<TResult> onActionFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ when this == Expired => onExpired(),
            _ when this == ActionFailed => onActionFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onApproved,
        Action onRejected,
        Action onExpired,
        Action onActionFailed,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else if (this == Expired) onExpired();
        else if (this == ActionFailed) onActionFailed();
        else otherwise(Value);
    }
}
