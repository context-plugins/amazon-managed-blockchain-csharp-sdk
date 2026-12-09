using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The current status of the network.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusWithoutUpdating>))]
public sealed class StatusWithoutUpdating : OpenStringEnum<StatusWithoutUpdating>
{
    private StatusWithoutUpdating(string value) : base(value)
    {
    }

    public static readonly StatusWithoutUpdating Creating = new("CREATING");

    public static readonly StatusWithoutUpdating Available = new("AVAILABLE");

    public static readonly StatusWithoutUpdating CreateFailed = new("CREATE_FAILED");

    public static readonly StatusWithoutUpdating Deleting = new("DELETING");

    public static readonly StatusWithoutUpdating Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onAvailable,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Available => onAvailable(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onAvailable,
        Action onCreateFailed,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Available) onAvailable();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
