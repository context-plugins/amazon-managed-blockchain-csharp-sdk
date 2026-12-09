<!-- Generated file — do not edit; regenerated with the SDK. -->

# Accessors — operations

Accessor: `client.Accessors` · Source: `src/AmazonManagedBlockchain/Api/Accessors.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccessor

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccessor(CreateAccessorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAccessorOutput`
- **Error**: `ApiException<CreateAccessorError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetResourceLimitExceededException([NotNullWhen(true)] out ResourceLimitExceededException? value)` [429] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccessorRequest` | `src/AmazonManagedBlockchain/Requests/Accessors/CreateAccessorRequest.cs` |
| `AccessorsRequest` | `src/AmazonManagedBlockchain/Models/AccessorsRequest.cs` |
| `CreateAccessorOutput` | `src/AmazonManagedBlockchain/Models/CreateAccessorOutput.cs` |
| `CreateAccessorError` | `src/AmazonManagedBlockchain/Errors/CreateAccessorError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonManagedBlockchain/Models/ResourceAlreadyExistsException.cs` |
| `ResourceLimitExceededException` | `src/AmazonManagedBlockchain/Models/ResourceLimitExceededException.cs` |

### DeleteAccessor

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccessor(DeleteAccessorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccessorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAccessorError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessorRequest` | `src/AmazonManagedBlockchain/Requests/Accessors/DeleteAccessorRequest.cs` |
| `DeleteAccessorError` | `src/AmazonManagedBlockchain/Errors/DeleteAccessorError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |

### GetAccessor

- **Auth**: `options.Sigv4`
- **Signature**: `GetAccessor(GetAccessorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccessorId`
- **Returns**: `GetAccessorOutput`
- **Error**: `ApiException<GetAccessorError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessorRequest` | `src/AmazonManagedBlockchain/Requests/Accessors/GetAccessorRequest.cs` |
| `GetAccessorOutput` | `src/AmazonManagedBlockchain/Models/GetAccessorOutput.cs` |
| `GetAccessorError` | `src/AmazonManagedBlockchain/Errors/GetAccessorError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |

### ListAccessors

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccessors(ListAccessorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `networkType` ← `NetworkType`
- **Returns**: `ListAccessorsOutput`
- **Error**: `ApiException<ListAccessorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccessorsRequest` | `src/AmazonManagedBlockchain/Requests/Accessors/ListAccessorsRequest.cs` |
| `NetworkTypeListAccessors` | `src/AmazonManagedBlockchain/Models/Enums/NetworkTypeListAccessors.cs` |
| `ListAccessorsOutput` | `src/AmazonManagedBlockchain/Models/ListAccessorsOutput.cs` |
| `ListAccessorsError` | `src/AmazonManagedBlockchain/Errors/ListAccessorsError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |

