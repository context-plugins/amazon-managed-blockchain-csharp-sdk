using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonManagedBlockchain.Core;
using AmazonManagedBlockchain.Core.Exceptions;
using AmazonManagedBlockchain.Core.Models;
using AmazonManagedBlockchain.Core.Request;
using AmazonManagedBlockchain.Core.Response;
using AmazonManagedBlockchain.Errors;
using AmazonManagedBlockchain.Models;
using AmazonManagedBlockchain.Requests.Operations;

namespace AmazonManagedBlockchain.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Token Balance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetTokenBalanceOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetTokenBalanceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the token balance for a batch of tokens by using the BatchGetTokenBalance action for every token in the request. Only the native tokens BTC and ETH, and the ERC-20, ERC-721, and ERC 1155 token standards are supported.
    /// </remarks>
    public Task<BatchGetTokenBalanceOutput> BatchGetTokenBalance(BatchGetTokenBalanceOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonManagedBlockchainOperationsApi("/batch-get-token-balance"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetTokenBalanceOutput>(),
            BatchGetTokenBalanceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Asset Contract
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAssetContractOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAssetContractError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the information about a specific contract deployed on the blockchain. The Bitcoin blockchain networks do not support this operation. Metadata is currently only available for some ERC-20 contracts. Metadata will be available for additional contracts in the future.
    /// </remarks>
    public Task<GetAssetContractOutput> GetAssetContract(GetAssetContractOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonManagedBlockchainOperationsApi("/get-asset-contract"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetAssetContractOutput>(),
            GetAssetContractError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Token Balance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTokenBalanceOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTokenBalanceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the balance of a specific token, including native tokens, for a given address (wallet or contract) on the blockchain. Only the native tokens BTC and ETH, and the ERC-20, ERC-721, and ERC 1155 token standards are supported.
    /// </remarks>
    public Task<GetTokenBalanceOutput> GetTokenBalance(GetTokenBalanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonManagedBlockchainOperationsApi("/get-token-balance"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetTokenBalanceOutput>(),
            GetTokenBalanceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Transaction
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTransactionOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTransactionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the details of a transaction. This action will return transaction details for all transactions that are confirmed on the blockchain, even if they have not reached finality.
    /// </remarks>
    public Task<GetTransactionOutput> GetTransaction(GetTransactionOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonManagedBlockchainOperationsApi("/get-transaction"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetTransactionOutput>(),
            GetTransactionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Contracts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssetContractsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssetContractsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all the contracts for a given contract type deployed by an address (either a contract address or a wallet address). The Bitcoin blockchain networks do not support this operation.
    /// </remarks>
    public Task<ListAssetContractsOutput> ListAssetContracts(ListAssetContractsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonManagedBlockchainOperationsApi("/list-asset-contracts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAssetContractsOutput>(),
            ListAssetContractsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Filtered Transaction Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFilteredTransactionEventsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFilteredTransactionEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all the transaction events for an address on the blockchain. This operation is only supported on the Bitcoin networks.
    /// </remarks>
    public Task<ListFilteredTransactionEventsOutput> ListFilteredTransactionEvents(ListFilteredTransactionEventsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonManagedBlockchainOperationsApi("/list-filtered-transaction-events"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListFilteredTransactionEventsOutput>(),
            ListFilteredTransactionEventsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Token Balances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTokenBalancesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTokenBalancesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This action returns the following for a given blockchain network: Lists all token balances owned by an address (either a contract address or a wallet address). Lists all token balances for all tokens created by a contract. Lists all token balances for a given token. You must always specify the network property of the tokenFilter when using this operation.
    /// </remarks>
    public Task<ListTokenBalancesOutput> ListTokenBalances(ListTokenBalancesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonManagedBlockchainOperationsApi("/list-token-balances"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListTokenBalancesOutput>(),
            ListTokenBalancesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Transaction Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTransactionEventsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTransactionEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all the transaction events for a transaction This action will return transaction details for all transactions that are confirmed on the blockchain, even if they have not reached finality.
    /// </remarks>
    public Task<ListTransactionEventsOutput> ListTransactionEvents(ListTransactionEventsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonManagedBlockchainOperationsApi("/list-transaction-events"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListTransactionEventsOutput>(),
            ListTransactionEventsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Transactions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTransactionsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTransactionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all the transaction events for a transaction.
    /// </remarks>
    public Task<ListTransactionsOutput> ListTransactions(ListTransactionsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonManagedBlockchainOperationsApi("/list-transactions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListTransactionsOutput>(),
            ListTransactionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
