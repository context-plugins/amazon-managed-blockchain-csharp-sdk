using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The current status of the accessor.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Available = new("AVAILABLE");

    public static readonly Status PendingDeletion = new("PENDING_DELETION");

    public static readonly Status Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onPendingDeletion,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == PendingDeletion => onPendingDeletion(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onPendingDeletion, Action onDeleted, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == PendingDeletion) onPendingDeletion();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
