using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record TransactionEvent
{
    /// <summary>
    /// The blockchain network where the transaction occurred.
    /// </summary>
    [JsonPropertyName("network")]
    public required string Network
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The hash of a transaction. It is generated when a transaction is created.
    /// </summary>
    [JsonPropertyName("transactionHash")]
    public required string TransactionHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of transaction event.
    /// </summary>
    [JsonPropertyName("eventType")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The wallet address initiating the transaction. It can either be a public key or a contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("from")]
    public string? From { get; init; }

    /// <summary>
    /// The wallet address receiving the transaction. It can either be a public key or a contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("to")]
    public string? To { get; init; }

    /// <summary>
    /// The value that was transacted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    /// <summary>
    /// The blockchain address for the contract
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contractAddress")]
    public string? ContractAddress { get; init; }

    /// <summary>
    /// The unique identifier for the token involved in the transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenId")]
    public string? TokenId { get; init; }

    /// <summary>
    /// The identifier of a Bitcoin transaction. It is generated when a transaction is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transactionId")]
    public string? TransactionId { get; init; }

    /// <summary>
    /// The position of the transaction output in the transaction output list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("voutIndex")]
    public int? VoutIndex { get; init; }

    /// <summary>
    /// Specifies if the transaction output is spent or unspent. This is only returned for BITCOIN_VOUT event types. This is only returned for BITCOIN_VOUT event types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("voutSpent")]
    public bool? VoutSpent { get; init; }

    /// <summary>
    /// The transactionId that created the spent transaction output. This is only returned for BITCOIN_VIN event types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spentVoutTransactionId")]
    public string? SpentVoutTransactionId { get; init; }

    /// <summary>
    /// The transactionHash that created the spent transaction output. This is only returned for BITCOIN_VIN event types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spentVoutTransactionHash")]
    public string? SpentVoutTransactionHash { get; init; }

    /// <summary>
    /// The position of the spent transaction output in the output list of the creating transaction. This is only returned for BITCOIN_VIN event types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spentVoutIndex")]
    public int? SpentVoutIndex { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blockchainInstant")]
    public BlockchainInstant? BlockchainInstant { get; init; }

    /// <summary>
    /// This container specifies whether the transaction has reached Finality.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confirmationStatus")]
    public string? ConfirmationStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
