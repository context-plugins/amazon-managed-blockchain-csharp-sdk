using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Enum;

namespace AmazonManagedBlockchain.Models.Enums;

/// <summary>
/// The value of the vote.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VoteNetworksProposalsVotesRequest>))]
public sealed class VoteNetworksProposalsVotesRequest : OpenStringEnum<VoteNetworksProposalsVotesRequest>
{
    private VoteNetworksProposalsVotesRequest(string value) : base(value)
    {
    }

    public static readonly VoteNetworksProposalsVotesRequest Yes = new("YES");

    public static readonly VoteNetworksProposalsVotesRequest No = new("NO");

    public TResult Match<TResult>(Func<TResult> onYes, Func<TResult> onNo, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Yes => onYes(),
            _ when this == No => onNo(),
            _ => otherwise(Value)
        };

    public void Match(Action onYes, Action onNo, Action<string> otherwise)
    {
        if (this == Yes) onYes();
        else if (this == No) onNo();
        else otherwise(Value);
    }
}
