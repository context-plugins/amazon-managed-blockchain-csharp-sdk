using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The state database that the node uses. Values are LevelDB or CouchDB. When using an Amazon Managed Blockchain network with Hyperledger Fabric version 1.4 or later, the default is CouchDB. Applies only to Hyperledger Fabric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateDbNodeConfiguration>))]
public sealed class StateDbNodeConfiguration : OpenStringEnum<StateDbNodeConfiguration>
{
    private StateDbNodeConfiguration(string value) : base(value)
    {
    }

    public static readonly StateDbNodeConfiguration LevelDb = new("LevelDB");

    public static readonly StateDbNodeConfiguration CouchDb = new("CouchDB");

    public TResult Match<TResult>(Func<TResult> onLevelDb, Func<TResult> onCouchDb, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LevelDb => onLevelDb(),
            _ when this == CouchDb => onCouchDb(),
            _ => otherwise(Value)
        };

    public void Match(Action onLevelDb, Action onCouchDb, Action<string> otherwise)
    {
        if (this == LevelDb) onLevelDb();
        else if (this == CouchDb) onCouchDb();
        else otherwise(Value);
    }
}
