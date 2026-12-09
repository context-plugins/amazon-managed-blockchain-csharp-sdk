<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonManagedBlockchain/Api/Operations.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetTokenBalance

- **Server group**: `DefaultAmazonManagedBlockchainOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetTokenBalance(BatchGetTokenBalanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetTokenBalanceOutput`
- **Error**: `ApiException<BatchGetTokenBalanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetManagedblockchainQueryAccessDeniedException([NotNullWhen(true)] out ManagedblockchainQueryAccessDeniedException? value)` [403] · `TryGetManagedblockchainQueryResourceNotFoundException([NotNullWhen(true)] out ManagedblockchainQueryResourceNotFoundException? value)` [404] · `TryGetManagedblockchainQueryThrottlingException([NotNullWhen(true)] out ManagedblockchainQueryThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetTokenBalanceOperationRequest` | `src/AmazonManagedBlockchain/Requests/Operations/BatchGetTokenBalanceOperationRequest.cs` |
| `BatchGetTokenBalanceRequest` | `src/AmazonManagedBlockchain/Models/BatchGetTokenBalanceRequest.cs` |
| `BatchGetTokenBalanceOutput` | `src/AmazonManagedBlockchain/Models/BatchGetTokenBalanceOutput.cs` |
| `BatchGetTokenBalanceError` | `src/AmazonManagedBlockchain/Errors/BatchGetTokenBalanceError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedBlockchain/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedBlockchain/Models/ServiceQuotaExceededException.cs` |
| `ManagedblockchainQueryAccessDeniedException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryAccessDeniedException.cs` |
| `ManagedblockchainQueryResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryResourceNotFoundException.cs` |
| `ManagedblockchainQueryThrottlingException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedBlockchain/Models/InternalServerException.cs` |

### GetAssetContract

- **Server group**: `DefaultAmazonManagedBlockchainOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAssetContract(GetAssetContractOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetAssetContractOutput`
- **Error**: `ApiException<GetAssetContractError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetManagedblockchainQueryAccessDeniedException([NotNullWhen(true)] out ManagedblockchainQueryAccessDeniedException? value)` [403] · `TryGetManagedblockchainQueryResourceNotFoundException([NotNullWhen(true)] out ManagedblockchainQueryResourceNotFoundException? value)` [404] · `TryGetManagedblockchainQueryThrottlingException([NotNullWhen(true)] out ManagedblockchainQueryThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAssetContractOperationRequest` | `src/AmazonManagedBlockchain/Requests/Operations/GetAssetContractOperationRequest.cs` |
| `GetAssetContractRequest` | `src/AmazonManagedBlockchain/Models/GetAssetContractRequest.cs` |
| `GetAssetContractOutput` | `src/AmazonManagedBlockchain/Models/GetAssetContractOutput.cs` |
| `GetAssetContractError` | `src/AmazonManagedBlockchain/Errors/GetAssetContractError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedBlockchain/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedBlockchain/Models/ServiceQuotaExceededException.cs` |
| `ManagedblockchainQueryAccessDeniedException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryAccessDeniedException.cs` |
| `ManagedblockchainQueryResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryResourceNotFoundException.cs` |
| `ManagedblockchainQueryThrottlingException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedBlockchain/Models/InternalServerException.cs` |

### GetTokenBalance

- **Server group**: `DefaultAmazonManagedBlockchainOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetTokenBalance(GetTokenBalanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetTokenBalanceOutput`
- **Error**: `ApiException<GetTokenBalanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetManagedblockchainQueryAccessDeniedException([NotNullWhen(true)] out ManagedblockchainQueryAccessDeniedException? value)` [403] · `TryGetManagedblockchainQueryResourceNotFoundException([NotNullWhen(true)] out ManagedblockchainQueryResourceNotFoundException? value)` [404] · `TryGetManagedblockchainQueryThrottlingException([NotNullWhen(true)] out ManagedblockchainQueryThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTokenBalanceRequest` | `src/AmazonManagedBlockchain/Requests/Operations/GetTokenBalanceRequest.cs` |
| `BatchGetTokenBalanceInputItem` | `src/AmazonManagedBlockchain/Models/BatchGetTokenBalanceInputItem.cs` |
| `GetTokenBalanceOutput` | `src/AmazonManagedBlockchain/Models/GetTokenBalanceOutput.cs` |
| `GetTokenBalanceError` | `src/AmazonManagedBlockchain/Errors/GetTokenBalanceError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedBlockchain/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedBlockchain/Models/ServiceQuotaExceededException.cs` |
| `ManagedblockchainQueryAccessDeniedException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryAccessDeniedException.cs` |
| `ManagedblockchainQueryResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryResourceNotFoundException.cs` |
| `ManagedblockchainQueryThrottlingException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedBlockchain/Models/InternalServerException.cs` |

### GetTransaction

- **Server group**: `DefaultAmazonManagedBlockchainOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetTransaction(GetTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetTransactionOutput`
- **Error**: `ApiException<GetTransactionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetManagedblockchainQueryAccessDeniedException([NotNullWhen(true)] out ManagedblockchainQueryAccessDeniedException? value)` [403] · `TryGetManagedblockchainQueryResourceNotFoundException([NotNullWhen(true)] out ManagedblockchainQueryResourceNotFoundException? value)` [404] · `TryGetManagedblockchainQueryThrottlingException([NotNullWhen(true)] out ManagedblockchainQueryThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTransactionOperationRequest` | `src/AmazonManagedBlockchain/Requests/Operations/GetTransactionOperationRequest.cs` |
| `GetTransactionRequest` | `src/AmazonManagedBlockchain/Models/GetTransactionRequest.cs` |
| `GetTransactionOutput` | `src/AmazonManagedBlockchain/Models/GetTransactionOutput.cs` |
| `GetTransactionError` | `src/AmazonManagedBlockchain/Errors/GetTransactionError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedBlockchain/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedBlockchain/Models/ServiceQuotaExceededException.cs` |
| `ManagedblockchainQueryAccessDeniedException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryAccessDeniedException.cs` |
| `ManagedblockchainQueryResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryResourceNotFoundException.cs` |
| `ManagedblockchainQueryThrottlingException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedBlockchain/Models/InternalServerException.cs` |

### ListAssetContracts

- **Server group**: `DefaultAmazonManagedBlockchainOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAssetContracts(ListAssetContractsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListAssetContractsOutput`
- **Error**: `ApiException<ListAssetContractsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetManagedblockchainQueryAccessDeniedException([NotNullWhen(true)] out ManagedblockchainQueryAccessDeniedException? value)` [403] · `TryGetManagedblockchainQueryThrottlingException([NotNullWhen(true)] out ManagedblockchainQueryThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssetContractsOperationRequest` | `src/AmazonManagedBlockchain/Requests/Operations/ListAssetContractsOperationRequest.cs` |
| `ListAssetContractsRequest` | `src/AmazonManagedBlockchain/Models/ListAssetContractsRequest.cs` |
| `ListAssetContractsOutput` | `src/AmazonManagedBlockchain/Models/ListAssetContractsOutput.cs` |
| `ListAssetContractsError` | `src/AmazonManagedBlockchain/Errors/ListAssetContractsError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedBlockchain/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedBlockchain/Models/ServiceQuotaExceededException.cs` |
| `ManagedblockchainQueryAccessDeniedException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryAccessDeniedException.cs` |
| `ManagedblockchainQueryThrottlingException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedBlockchain/Models/InternalServerException.cs` |

### ListFilteredTransactionEvents

- **Server group**: `DefaultAmazonManagedBlockchainOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListFilteredTransactionEvents(ListFilteredTransactionEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListFilteredTransactionEventsOutput`
- **Error**: `ApiException<ListFilteredTransactionEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetManagedblockchainQueryAccessDeniedException([NotNullWhen(true)] out ManagedblockchainQueryAccessDeniedException? value)` [403] · `TryGetManagedblockchainQueryThrottlingException([NotNullWhen(true)] out ManagedblockchainQueryThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFilteredTransactionEventsOperationRequest` | `src/AmazonManagedBlockchain/Requests/Operations/ListFilteredTransactionEventsOperationRequest.cs` |
| `ListFilteredTransactionEventsRequest` | `src/AmazonManagedBlockchain/Models/ListFilteredTransactionEventsRequest.cs` |
| `ListFilteredTransactionEventsOutput` | `src/AmazonManagedBlockchain/Models/ListFilteredTransactionEventsOutput.cs` |
| `ListFilteredTransactionEventsError` | `src/AmazonManagedBlockchain/Errors/ListFilteredTransactionEventsError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedBlockchain/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedBlockchain/Models/ServiceQuotaExceededException.cs` |
| `ManagedblockchainQueryAccessDeniedException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryAccessDeniedException.cs` |
| `ManagedblockchainQueryThrottlingException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedBlockchain/Models/InternalServerException.cs` |

### ListTokenBalances

- **Server group**: `DefaultAmazonManagedBlockchainOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTokenBalances(ListTokenBalancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListTokenBalancesOutput`
- **Error**: `ApiException<ListTokenBalancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetManagedblockchainQueryAccessDeniedException([NotNullWhen(true)] out ManagedblockchainQueryAccessDeniedException? value)` [403] · `TryGetManagedblockchainQueryThrottlingException([NotNullWhen(true)] out ManagedblockchainQueryThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTokenBalancesOperationRequest` | `src/AmazonManagedBlockchain/Requests/Operations/ListTokenBalancesOperationRequest.cs` |
| `ListTokenBalancesRequest` | `src/AmazonManagedBlockchain/Models/ListTokenBalancesRequest.cs` |
| `ListTokenBalancesOutput` | `src/AmazonManagedBlockchain/Models/ListTokenBalancesOutput.cs` |
| `ListTokenBalancesError` | `src/AmazonManagedBlockchain/Errors/ListTokenBalancesError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedBlockchain/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedBlockchain/Models/ServiceQuotaExceededException.cs` |
| `ManagedblockchainQueryAccessDeniedException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryAccessDeniedException.cs` |
| `ManagedblockchainQueryThrottlingException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedBlockchain/Models/InternalServerException.cs` |

### ListTransactionEvents

- **Server group**: `DefaultAmazonManagedBlockchainOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTransactionEvents(ListTransactionEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListTransactionEventsOutput`
- **Error**: `ApiException<ListTransactionEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetManagedblockchainQueryAccessDeniedException([NotNullWhen(true)] out ManagedblockchainQueryAccessDeniedException? value)` [403] · `TryGetManagedblockchainQueryThrottlingException([NotNullWhen(true)] out ManagedblockchainQueryThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTransactionEventsOperationRequest` | `src/AmazonManagedBlockchain/Requests/Operations/ListTransactionEventsOperationRequest.cs` |
| `ListTransactionEventsRequest` | `src/AmazonManagedBlockchain/Models/ListTransactionEventsRequest.cs` |
| `ListTransactionEventsOutput` | `src/AmazonManagedBlockchain/Models/ListTransactionEventsOutput.cs` |
| `ListTransactionEventsError` | `src/AmazonManagedBlockchain/Errors/ListTransactionEventsError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedBlockchain/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedBlockchain/Models/ServiceQuotaExceededException.cs` |
| `ManagedblockchainQueryAccessDeniedException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryAccessDeniedException.cs` |
| `ManagedblockchainQueryThrottlingException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedBlockchain/Models/InternalServerException.cs` |

### ListTransactions

- **Server group**: `DefaultAmazonManagedBlockchainOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTransactions(ListTransactionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListTransactionsOutput`
- **Error**: `ApiException<ListTransactionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetManagedblockchainQueryAccessDeniedException([NotNullWhen(true)] out ManagedblockchainQueryAccessDeniedException? value)` [403] · `TryGetManagedblockchainQueryThrottlingException([NotNullWhen(true)] out ManagedblockchainQueryThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTransactionsOperationRequest` | `src/AmazonManagedBlockchain/Requests/Operations/ListTransactionsOperationRequest.cs` |
| `ListTransactionsRequest` | `src/AmazonManagedBlockchain/Models/ListTransactionsRequest.cs` |
| `ListTransactionsOutput` | `src/AmazonManagedBlockchain/Models/ListTransactionsOutput.cs` |
| `ListTransactionsError` | `src/AmazonManagedBlockchain/Errors/ListTransactionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonManagedBlockchain/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonManagedBlockchain/Models/ServiceQuotaExceededException.cs` |
| `ManagedblockchainQueryAccessDeniedException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryAccessDeniedException.cs` |
| `ManagedblockchainQueryThrottlingException` | `src/AmazonManagedBlockchain/Models/ManagedblockchainQueryThrottlingException.cs` |
| `InternalServerException` | `src/AmazonManagedBlockchain/Models/InternalServerException.cs` |

