using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListMembers>))]
public sealed class StatusListMembers : OpenStringEnum<StatusListMembers>
{
    private StatusListMembers(string value) : base(value)
    {
    }

    public static readonly StatusListMembers Creating = new("CREATING");

    public static readonly StatusListMembers Available = new("AVAILABLE");

    public static readonly StatusListMembers CreateFailed = new("CREATE_FAILED");

    public static readonly StatusListMembers Updating = new("UPDATING");

    public static readonly StatusListMembers Deleting = new("DELETING");

    public static readonly StatusListMembers Deleted = new("DELETED");

    public static readonly StatusListMembers InaccessibleEncryptionKey = new("INACCESSIBLE_ENCRYPTION_KEY");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onAvailable,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onInaccessibleEncryptionKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Available => onAvailable(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == InaccessibleEncryptionKey => onInaccessibleEncryptionKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onAvailable,
        Action onCreateFailed,
        Action onUpdating,
        Action onDeleting,
        Action onDeleted,
        Action onInaccessibleEncryptionKey,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Available) onAvailable();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == InaccessibleEncryptionKey) onInaccessibleEncryptionKey();
        else otherwise(Value);
    }
}
