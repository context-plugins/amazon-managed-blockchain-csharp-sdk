using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record AssetContract
{
    [JsonPropertyName("contractIdentifier")]
    public required ContractIdentifier ContractIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The token standard of the contract.
    /// </summary>
    [JsonPropertyName("tokenStandard")]
    public required string TokenStandard
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The address of the contract deployer.
    /// </summary>
    [JsonPropertyName("deployerAddress")]
    public required string DeployerAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
