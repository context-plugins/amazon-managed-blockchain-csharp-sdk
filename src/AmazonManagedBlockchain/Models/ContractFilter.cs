using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record ContractFilter
{
    /// <summary>
    /// The blockchain network of the contract.
    /// </summary>
    [JsonPropertyName("network")]
    public required string Network
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The container for the token standard.
    /// </summary>
    [JsonPropertyName("tokenStandard")]
    public required string TokenStandard
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The network address of the deployer.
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
