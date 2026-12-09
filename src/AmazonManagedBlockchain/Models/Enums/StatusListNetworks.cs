using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListNetworks>))]
public sealed class StatusListNetworks : OpenStringEnum<StatusListNetworks>
{
    private StatusListNetworks(string value) : base(value)
    {
    }

    public static readonly StatusListNetworks Creating = new("CREATING");

    public static readonly StatusListNetworks Available = new("AVAILABLE");

    public static readonly StatusListNetworks CreateFailed = new("CREATE_FAILED");

    public static readonly StatusListNetworks Deleting = new("DELETING");

    public static readonly StatusListNetworks Deleted = new("DELETED");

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
