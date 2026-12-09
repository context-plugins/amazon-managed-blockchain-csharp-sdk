using System;
using System.Text.Json.Serialization;
using AmazonManagedBlockchain.Core.Models;

namespace AmazonManagedBlockchain.Models;

public record Transaction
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
    /// The block hash is a unique identifier for a block. It is a fixed-size string that is calculated by using the information in the block. The block hash is used to verify the integrity of the data in the block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blockHash")]
    public string? BlockHash { get; init; }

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
    /// The block number in which the transaction is recorded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blockNumber")]
    public string? BlockNumber { get; init; }

    /// <summary>
    /// The Timestamp of the transaction.
    /// </summary>
    [JsonPropertyName("transactionTimestamp")]
    public required string TransactionTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The index of the transaction within a blockchain.
    /// </summary>
    [JsonPropertyName("transactionIndex")]
    public required int TransactionIndex { get; init; }

    /// <summary>
    /// The number of transactions in the block.
    /// </summary>
    [JsonPropertyName("numberOfTransactions")]
    public required int NumberOfTransactions { get; init; }

    /// <summary>
    /// The identifier of the transaction. It is generated whenever a transaction is verified and added to the blockchain.
    /// </summary>
    [JsonPropertyName("to")]
    public required string To
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The initiator of the transaction. It is either in the form a public key or a contract address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("from")]
    public string? From { get; init; }

    /// <summary>
    /// The blockchain address for the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contractAddress")]
    public string? ContractAddress { get; init; }

    /// <summary>
    /// The amount of gas used for the transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gasUsed")]
    public string? GasUsed { get; init; }

    /// <summary>
    /// The amount of gas used up to the specified point in the block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cumulativeGasUsed")]
    public string? CumulativeGasUsed { get; init; }

    /// <summary>
    /// The effective gas price.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveGasPrice")]
    public string? EffectiveGasPrice { get; init; }

    /// <summary>
    /// The signature of the transaction. The Z coordinate of a point V.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signatureV")]
    public int? SignatureV { get; init; }

    /// <summary>
    /// The signature of the transaction. The X coordinate of a point R.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signatureR")]
    public string? SignatureR { get; init; }

    /// <summary>
    /// The signature of the transaction. The Y coordinate of a point S.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signatureS")]
    public string? SignatureS { get; init; }

    /// <summary>
    /// The transaction fee.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transactionFee")]
    public string? TransactionFee { get; init; }

    /// <summary>
    /// The identifier of a Bitcoin transaction. It is generated when a transaction is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transactionId")]
    public string? TransactionId { get; init; }

    /// <summary>
    /// Specifies whether the transaction has reached Finality.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confirmationStatus")]
    public string? ConfirmationStatus { get; init; }

    /// <summary>
    /// Identifies whether the transaction has succeeded or failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionStatus")]
    public string? ExecutionStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
