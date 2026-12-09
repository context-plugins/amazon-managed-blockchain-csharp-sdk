using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The status of the node. CREATING - The Amazon Web Services account is in the process of creating a node. AVAILABLE - The node has been created and can participate in the network. UNHEALTHY - The node is impaired and might not function as expected. Amazon Managed Blockchain automatically finds nodes in this state and tries to recover them. If a node is recoverable, it returns to AVAILABLE. Otherwise, it moves to FAILED status. CREATE_FAILED - The Amazon Web Services account attempted to create a node and creation failed. UPDATING - The node is in the process of being updated. DELETING - The nod
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusNode>))]
public sealed class StatusNode : OpenStringEnum<StatusNode>
{
    private StatusNode(string value) : base(value)
    {
    }

    public static readonly StatusNode Creating = new("CREATING");

    public static readonly StatusNode Available = new("AVAILABLE");

    public static readonly StatusNode Unhealthy = new("UNHEALTHY");

    public static readonly StatusNode CreateFailed = new("CREATE_FAILED");

    public static readonly StatusNode Updating = new("UPDATING");

    public static readonly StatusNode Deleting = new("DELETING");

    public static readonly StatusNode Deleted = new("DELETED");

    public static readonly StatusNode Failed = new("FAILED");

    public static readonly StatusNode InaccessibleEncryptionKey = new("INACCESSIBLE_ENCRYPTION_KEY");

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
