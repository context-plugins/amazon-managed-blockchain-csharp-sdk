using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The status of a member. CREATING - The Amazon Web Services account is in the process of creating a member. AVAILABLE - The member has been created and can participate in the network. CREATE_FAILED - The Amazon Web Services account attempted to create a member and creation failed. UPDATING - The member is in the process of being updated. DELETING - The member and all associated resources are in the process of being deleted. Either the Amazon Web Services account that owns the member deleted it, or the member is being deleted as the result of an APPROVED PROPOSAL to remove the member. DELETED -
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonManagedBlockchainNetworksApi>))]
public sealed class StatusAmazonManagedBlockchainNetworksApi : OpenStringEnum<StatusAmazonManagedBlockchainNetworksApi>
{
    private StatusAmazonManagedBlockchainNetworksApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonManagedBlockchainNetworksApi Creating = new("CREATING");

    public static readonly StatusAmazonManagedBlockchainNetworksApi Available = new("AVAILABLE");

    public static readonly StatusAmazonManagedBlockchainNetworksApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusAmazonManagedBlockchainNetworksApi Updating = new("UPDATING");

    public static readonly StatusAmazonManagedBlockchainNetworksApi Deleting = new("DELETING");

    public static readonly StatusAmazonManagedBlockchainNetworksApi Deleted = new("DELETED");

    public static readonly StatusAmazonManagedBlockchainNetworksApi InaccessibleEncryptionKey = new(
        "INACCESSIBLE_ENCRYPTION_KEY");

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
