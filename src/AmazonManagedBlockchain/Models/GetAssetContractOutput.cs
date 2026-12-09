using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record GetAssetContractOutput
{
    [JsonPropertyName("contractIdentifier")]
    public required ContractIdentifier ContractIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The token standard of the contract requested.
    /// </summary>
    [JsonPropertyName("tokenStandard")]
    public required string TokenStandard
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The address of the deployer of contract.
    /// </summary>
    [JsonPropertyName("deployerAddress")]
    public required string DeployerAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public ContractMetadata? Metadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
