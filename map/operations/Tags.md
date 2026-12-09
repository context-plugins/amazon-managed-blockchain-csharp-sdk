<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonManagedBlockchain/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceNotReadyException([NotNullWhen(true)] out ResourceNotReadyException? value)` [409] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonManagedBlockchain/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonManagedBlockchain/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonManagedBlockchain/Errors/ListTagsForResourceError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |
| `ResourceNotReadyException` | `src/AmazonManagedBlockchain/Models/ResourceNotReadyException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceNotReadyException([NotNullWhen(true)] out ResourceNotReadyException? value)` [409] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonManagedBlockchain/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonManagedBlockchain/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonManagedBlockchain/Errors/TagResourceError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |
| `ResourceNotReadyException` | `src/AmazonManagedBlockchain/Models/ResourceNotReadyException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceNotReadyException([NotNullWhen(true)] out ResourceNotReadyException? value)` [409] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonManagedBlockchain/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonManagedBlockchain/Errors/UntagResourceError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |
| `ResourceNotReadyException` | `src/AmazonManagedBlockchain/Models/ResourceNotReadyException.cs` |

