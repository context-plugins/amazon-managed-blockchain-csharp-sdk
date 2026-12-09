<!-- Generated file — do not edit; regenerated with the SDK. -->

# Invitations — operations

Accessor: `client.Invitations` · Source: `src/AmazonManagedBlockchain/Api/Invitations.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListInvitations

- **Auth**: `options.Sigv4`
- **Signature**: `ListInvitations(ListInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListInvitationsOutput`
- **Error**: `ApiException<ListInvitationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceLimitExceededException([NotNullWhen(true)] out ResourceLimitExceededException? value)` [429] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInvitationsRequest` | `src/AmazonManagedBlockchain/Requests/Invitations/ListInvitationsRequest.cs` |
| `ListInvitationsOutput` | `src/AmazonManagedBlockchain/Models/ListInvitationsOutput.cs` |
| `ListInvitationsError` | `src/AmazonManagedBlockchain/Errors/ListInvitationsError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |
| `ResourceLimitExceededException` | `src/AmazonManagedBlockchain/Models/ResourceLimitExceededException.cs` |

### RejectInvitation

- **Auth**: `options.Sigv4`
- **Signature**: `RejectInvitation(RejectInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InvitationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RejectInvitationError>` — **Case A (typed)**
- **Error accessors**: `TryGetIllegalActionException([NotNullWhen(true)] out IllegalActionException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectInvitationRequest` | `src/AmazonManagedBlockchain/Requests/Invitations/RejectInvitationRequest.cs` |
| `RejectInvitationError` | `src/AmazonManagedBlockchain/Errors/RejectInvitationError.cs` |
| `IllegalActionException` | `src/AmazonManagedBlockchain/Models/IllegalActionException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |

