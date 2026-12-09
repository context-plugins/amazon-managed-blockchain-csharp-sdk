using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Extensions;
using AmazonManagedBlockchain.Core.Models;
using AmazonManagedBlockchain.Models.Enums;

namespace AmazonManagedBlockchain.Models;

public record Proposal
{
    /// <summary>
    /// The unique identifier of the proposal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProposalId")]
    public string? ProposalId { get; init; }

    /// <summary>
    /// The unique identifier of the network for which the proposal is made.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkId")]
    public string? NetworkId { get; init; }

    /// <summary>
    /// The description of the proposal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Actions")]
    public ProposalActions? Actions { get; init; }

    /// <summary>
    /// The unique identifier of the member that created the proposal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProposedByMemberId")]
    public string? ProposedByMemberId { get; init; }

    /// <summary>
    /// The name of the member that created the proposal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProposedByMemberName")]
    public string? ProposedByMemberName { get; init; }

    /// <summary>
    /// The status of the proposal. Values are as follows: IN_PROGRESS - The proposal is active and open for member voting. APPROVED - The proposal was approved with sufficient YES votes among members according to the VotingPolicy specified for the Network. The specified proposal actions are carried out. REJECTED - The proposal was rejected with insufficient YES votes among members according to the VotingPolicy specified for the Network. The specified ProposalActions aren't carried out. EXPIRED - Members didn't cast the number of votes required to determine the proposal outcome before the proposal exp
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusInprogress? Status { get; init; }

    /// <summary>
    /// The date and time that the proposal was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The date and time that the proposal expires. This is the CreationDate plus the ProposalDurationInHours that is specified in the ProposalThresholdPolicy. After this date and time, if members haven't cast enough votes to determine the outcome according to the voting policy, the proposal is EXPIRED and Actions aren't carried out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationDate")]
    public DateTimeOffset? ExpirationDate { get; init; }

    /// <summary>
    /// The current total of YES votes cast on the proposal by members.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YesVoteCount")]
    public int? YesVoteCount { get; init; }

    /// <summary>
    /// The current total of NO votes cast on the proposal by members.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NoVoteCount")]
    public int? NoVoteCount { get; init; }

    /// <summary>
    /// The number of votes remaining to be cast on the proposal by members. In other words, the number of members minus the sum of YES votes and NO votes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutstandingVoteCount")]
    public int? OutstandingVoteCount { get; init; }

    /// <summary>
    /// Tags assigned to the proposal. Each tag consists of a key and optional value. For more information about tags, see Tagging Resources in the Amazon Managed Blockchain Ethereum Developer Guide, or Tagging Resources in the Amazon Managed Blockchain Hyperledger Fabric Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the proposal. For more information about ARNs and their format, see Amazon Resource Names (ARNs) in the Amazon Web Services General Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Proposal? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProposalId.ValueEquals(other.ProposalId)
            && NetworkId.ValueEquals(other.NetworkId)
            && Description.ValueEquals(other.Description)
            && Actions.ValueEquals(other.Actions)
            && ProposedByMemberId.ValueEquals(other.ProposedByMemberId)
            && ProposedByMemberName.ValueEquals(other.ProposedByMemberName)
            && Status.ValueEquals(other.Status)
            && CreationDate.ValueEquals(other.CreationDate)
            && ExpirationDate.ValueEquals(other.ExpirationDate)
            && YesVoteCount.ValueEquals(other.YesVoteCount)
            && NoVoteCount.ValueEquals(other.NoVoteCount)
            && OutstandingVoteCount.ValueEquals(other.OutstandingVoteCount)
            && Tags.ValueEquals(other.Tags)
            && Arn.ValueEquals(other.Arn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProposalId);
        hash.AddValue(NetworkId);
        hash.AddValue(Description);
        hash.AddValue(Actions);
        hash.AddValue(ProposedByMemberId);
        hash.AddValue(ProposedByMemberName);
        hash.AddValue(Status);
        hash.AddValue(CreationDate);
        hash.AddValue(ExpirationDate);
        hash.AddValue(YesVoteCount);
        hash.AddValue(NoVoteCount);
        hash.AddValue(OutstandingVoteCount);
        hash.AddValue(Tags);
        hash.AddValue(Arn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
