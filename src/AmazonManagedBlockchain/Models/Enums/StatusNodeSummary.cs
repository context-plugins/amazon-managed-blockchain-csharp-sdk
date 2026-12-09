using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The status of the node.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusNodeSummary>))]
public sealed class StatusNodeSummary : OpenStringEnum<StatusNodeSummary>
{
    private StatusNodeSummary(string value) : base(value)
    {
    }

    public static readonly StatusNodeSummary Creating = new("CREATING");

    public static readonly StatusNodeSummary Available = new("AVAILABLE");

    public static readonly StatusNodeSummary Unhealthy = new("UNHEALTHY");

    public static readonly StatusNodeSummary CreateFailed = new("CREATE_FAILED");

    public static readonly StatusNodeSummary Updating = new("UPDATING");

    public static readonly StatusNodeSummary Deleting = new("DELETING");

    public static readonly StatusNodeSummary Deleted = new("DELETED");

    public static readonly StatusNodeSummary Failed = new("FAILED");

    public static readonly StatusNodeSummary InaccessibleEncryptionKey = new("INACCESSIBLE_ENCRYPTION_KEY");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onAvailable,
        Func<TResult> onUnhealthy,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onFailed,
        Func<TResult> onInaccessibleEncryptionKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Available => onAvailable(),
            _ when this == Unhealthy => onUnhealthy(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failed => onFailed(),
            _ when this == InaccessibleEncryptionKey => onInaccessibleEncryptionKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onAvailable,
        Action onUnhealthy,
        Action onCreateFailed,
        Action onUpdating,
        Action onDeleting,
        Action onDeleted,
        Action onFailed,
        Action onInaccessibleEncryptionKey,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Available) onAvailable();
        else if (this == Unhealthy) onUnhealthy();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Failed) onFailed();
        else if (this == InaccessibleEncryptionKey) onInaccessibleEncryptionKey();
        else otherwise(Value);
    }
}
