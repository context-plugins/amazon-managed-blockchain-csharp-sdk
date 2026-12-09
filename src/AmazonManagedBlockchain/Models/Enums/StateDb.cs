using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The state database that the node uses. Values are LevelDB or CouchDB. Applies only to Hyperledger Fabric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateDb>))]
public sealed class StateDb : OpenStringEnum<StateDb>
{
    private StateDb(string value) : base(value)
    {
    }

    public static readonly StateDb LevelDb = new("LevelDB");

    public static readonly StateDb CouchDb = new("CouchDB");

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
