<!-- Generated file — do not edit; regenerated with the SDK. -->

# Networks — operations

Accessor: `client.Networks` · Source: `src/AmazonManagedBlockchain/Api/Networks.cs` · 18 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMember

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMember(CreateMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`
- **Returns**: `CreateMemberOutput`
- **Error**: `ApiException<CreateMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetResourceLimitExceededException([NotNullWhen(true)] out ResourceLimitExceededException? value)` [429] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMemberRequest` | `src/AmazonManagedBlockchain/Requests/Networks/CreateMemberRequest.cs` |
| `NetworksMembersRequest` | `src/AmazonManagedBlockchain/Models/NetworksMembersRequest.cs` |
| `CreateMemberOutput` | `src/AmazonManagedBlockchain/Models/CreateMemberOutput.cs` |
| `CreateMemberError` | `src/AmazonManagedBlockchain/Errors/CreateMemberError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonManagedBlockchain/Models/ResourceAlreadyExistsException.cs` |
| `ResourceLimitExceededException` | `src/AmazonManagedBlockchain/Models/ResourceLimitExceededException.cs` |

### CreateNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `CreateNetwork(CreateNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateNetworkOutput`
- **Error**: `ApiException<CreateNetworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetResourceLimitExceededException([NotNullWhen(true)] out ResourceLimitExceededException? value)` [429] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateNetworkRequest` | `src/AmazonManagedBlockchain/Requests/Networks/CreateNetworkRequest.cs` |
| `NetworksRequest` | `src/AmazonManagedBlockchain/Models/NetworksRequest.cs` |
| `CreateNetworkOutput` | `src/AmazonManagedBlockchain/Models/CreateNetworkOutput.cs` |
| `CreateNetworkError` | `src/AmazonManagedBlockchain/Errors/CreateNetworkError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonManagedBlockchain/Models/ResourceAlreadyExistsException.cs` |
| `ResourceLimitExceededException` | `src/AmazonManagedBlockchain/Models/ResourceLimitExceededException.cs` |

### CreateNode

- **Auth**: `options.Sigv4`
- **Signature**: `CreateNode(CreateNodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`
- **Returns**: `CreateNodeOutput`
- **Error**: `ApiException<CreateNodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetResourceLimitExceededException([NotNullWhen(true)] out ResourceLimitExceededException? value)` [429] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateNodeRequest` | `src/AmazonManagedBlockchain/Requests/Networks/CreateNodeRequest.cs` |
| `NetworksNodesRequest` | `src/AmazonManagedBlockchain/Models/NetworksNodesRequest.cs` |
| `CreateNodeOutput` | `src/AmazonManagedBlockchain/Models/CreateNodeOutput.cs` |
| `CreateNodeError` | `src/AmazonManagedBlockchain/Errors/CreateNodeError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonManagedBlockchain/Models/ResourceAlreadyExistsException.cs` |
| `ResourceLimitExceededException` | `src/AmazonManagedBlockchain/Models/ResourceLimitExceededException.cs` |

### CreateProposal

- **Auth**: `options.Sigv4`
- **Signature**: `CreateProposal(CreateProposalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`
- **Returns**: `CreateProposalOutput`
- **Error**: `ApiException<CreateProposalError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceNotReadyException([NotNullWhen(true)] out ResourceNotReadyException? value)` [409] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProposalRequest` | `src/AmazonManagedBlockchain/Requests/Networks/CreateProposalRequest.cs` |
| `NetworksProposalsRequest` | `src/AmazonManagedBlockchain/Models/NetworksProposalsRequest.cs` |
| `CreateProposalOutput` | `src/AmazonManagedBlockchain/Models/CreateProposalOutput.cs` |
| `CreateProposalError` | `src/AmazonManagedBlockchain/Errors/CreateProposalError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |
| `ResourceNotReadyException` | `src/AmazonManagedBlockchain/Models/ResourceNotReadyException.cs` |

### DeleteMember

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMember(DeleteMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`, `MemberId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceNotReadyException([NotNullWhen(true)] out ResourceNotReadyException? value)` [409] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMemberRequest` | `src/AmazonManagedBlockchain/Requests/Networks/DeleteMemberRequest.cs` |
| `DeleteMemberError` | `src/AmazonManagedBlockchain/Errors/DeleteMemberError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |
| `ResourceNotReadyException` | `src/AmazonManagedBlockchain/Models/ResourceNotReadyException.cs` |

### DeleteNode

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNode(DeleteNodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`, `NodeId`
- **Query params (wire ← C#)**: `memberId` ← `MemberId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteNodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceNotReadyException([NotNullWhen(true)] out ResourceNotReadyException? value)` [409] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteNodeRequest` | `src/AmazonManagedBlockchain/Requests/Networks/DeleteNodeRequest.cs` |
| `DeleteNodeError` | `src/AmazonManagedBlockchain/Errors/DeleteNodeError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |
| `ResourceNotReadyException` | `src/AmazonManagedBlockchain/Models/ResourceNotReadyException.cs` |

### GetMember

- **Auth**: `options.Sigv4`
- **Signature**: `GetMember(GetMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`, `MemberId`
- **Returns**: `GetMemberOutput`
- **Error**: `ApiException<GetMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMemberRequest` | `src/AmazonManagedBlockchain/Requests/Networks/GetMemberRequest.cs` |
| `GetMemberOutput` | `src/AmazonManagedBlockchain/Models/GetMemberOutput.cs` |
| `GetMemberError` | `src/AmazonManagedBlockchain/Errors/GetMemberError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |

### GetNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `GetNetwork(GetNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`
- **Returns**: `GetNetworkOutput`
- **Error**: `ApiException<GetNetworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNetworkRequest` | `src/AmazonManagedBlockchain/Requests/Networks/GetNetworkRequest.cs` |
| `GetNetworkOutput` | `src/AmazonManagedBlockchain/Models/GetNetworkOutput.cs` |
| `GetNetworkError` | `src/AmazonManagedBlockchain/Errors/GetNetworkError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |

### GetNode

- **Auth**: `options.Sigv4`
- **Signature**: `GetNode(GetNodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`, `NodeId`
- **Query params (wire ← C#)**: `memberId` ← `MemberId`
- **Returns**: `GetNodeOutput`
- **Error**: `ApiException<GetNodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNodeRequest` | `src/AmazonManagedBlockchain/Requests/Networks/GetNodeRequest.cs` |
| `GetNodeOutput` | `src/AmazonManagedBlockchain/Models/GetNodeOutput.cs` |
| `GetNodeError` | `src/AmazonManagedBlockchain/Errors/GetNodeError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |

### GetProposal

- **Auth**: `options.Sigv4`
- **Signature**: `GetProposal(GetProposalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`, `ProposalId`
- **Returns**: `GetProposalOutput`
- **Error**: `ApiException<GetProposalError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProposalRequest` | `src/AmazonManagedBlockchain/Requests/Networks/GetProposalRequest.cs` |
| `GetProposalOutput` | `src/AmazonManagedBlockchain/Models/GetProposalOutput.cs` |
| `GetProposalError` | `src/AmazonManagedBlockchain/Errors/GetProposalError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |

### ListMembers

- **Auth**: `options.Sigv4`
- **Signature**: `ListMembers(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`
- **Query params (wire ← C#)**: `name` ← `Name`, `status` ← `Status`, `isOwned` ← `IsOwned`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListMembersOutput`
- **Error**: `ApiException<ListMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMembersRequest` | `src/AmazonManagedBlockchain/Requests/Networks/ListMembersRequest.cs` |
| `StatusListMembers` | `src/AmazonManagedBlockchain/Models/Enums/StatusListMembers.cs` |
| `ListMembersOutput` | `src/AmazonManagedBlockchain/Models/ListMembersOutput.cs` |
| `ListMembersError` | `src/AmazonManagedBlockchain/Errors/ListMembersError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |

### ListNetworks

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworks(ListNetworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `name` ← `Name`, `framework` ← `Framework`, `status` ← `Status`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListNetworksOutput`
- **Error**: `ApiException<ListNetworksError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworksRequest` | `src/AmazonManagedBlockchain/Requests/Networks/ListNetworksRequest.cs` |
| `FrameworkListNetworks` | `src/AmazonManagedBlockchain/Models/Enums/FrameworkListNetworks.cs` |
| `StatusListNetworks` | `src/AmazonManagedBlockchain/Models/Enums/StatusListNetworks.cs` |
| `ListNetworksOutput` | `src/AmazonManagedBlockchain/Models/ListNetworksOutput.cs` |
| `ListNetworksError` | `src/AmazonManagedBlockchain/Errors/ListNetworksError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |

### ListNodes

- **Auth**: `options.Sigv4`
- **Signature**: `ListNodes(ListNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`
- **Query params (wire ← C#)**: `memberId` ← `MemberId`, `status` ← `Status`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListNodesOutput`
- **Error**: `ApiException<ListNodesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNodesRequest` | `src/AmazonManagedBlockchain/Requests/Networks/ListNodesRequest.cs` |
| `StatusListNodes` | `src/AmazonManagedBlockchain/Models/Enums/StatusListNodes.cs` |
| `ListNodesOutput` | `src/AmazonManagedBlockchain/Models/ListNodesOutput.cs` |
| `ListNodesError` | `src/AmazonManagedBlockchain/Errors/ListNodesError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |

### ListProposalVotes

- **Auth**: `options.Sigv4`
- **Signature**: `ListProposalVotes(ListProposalVotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`, `ProposalId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListProposalVotesOutput`
- **Error**: `ApiException<ListProposalVotesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProposalVotesRequest` | `src/AmazonManagedBlockchain/Requests/Networks/ListProposalVotesRequest.cs` |
| `ListProposalVotesOutput` | `src/AmazonManagedBlockchain/Models/ListProposalVotesOutput.cs` |
| `ListProposalVotesError` | `src/AmazonManagedBlockchain/Errors/ListProposalVotesError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |

### ListProposals

- **Auth**: `options.Sigv4`
- **Signature**: `ListProposals(ListProposalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListProposalsOutput`
- **Error**: `ApiException<ListProposalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProposalsRequest` | `src/AmazonManagedBlockchain/Requests/Networks/ListProposalsRequest.cs` |
| `ListProposalsOutput` | `src/AmazonManagedBlockchain/Models/ListProposalsOutput.cs` |
| `ListProposalsError` | `src/AmazonManagedBlockchain/Errors/ListProposalsError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |

### UpdateMember

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMember(UpdateMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`, `MemberId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMemberRequest` | `src/AmazonManagedBlockchain/Requests/Networks/UpdateMemberRequest.cs` |
| `NetworksMembersRequestUpdateMember` | `src/AmazonManagedBlockchain/Models/NetworksMembersRequestUpdateMember.cs` |
| `UpdateMemberError` | `src/AmazonManagedBlockchain/Errors/UpdateMemberError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |

### UpdateNode

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateNode(UpdateNodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`, `NodeId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateNodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateNodeRequest` | `src/AmazonManagedBlockchain/Requests/Networks/UpdateNodeRequest.cs` |
| `NetworksNodesRequestUpdateNode` | `src/AmazonManagedBlockchain/Models/NetworksNodesRequestUpdateNode.cs` |
| `UpdateNodeError` | `src/AmazonManagedBlockchain/Errors/UpdateNodeError.cs` |
| `InvalidRequestException` | `src/AmazonManagedBlockchain/Models/InvalidRequestException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |

### VoteOnProposal

- **Auth**: `options.Sigv4`
- **Signature**: `VoteOnProposal(VoteOnProposalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `NetworkId`, `ProposalId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<VoteOnProposalError>` — **Case A (typed)**
- **Error accessors**: `TryGetIllegalActionException([NotNullWhen(true)] out IllegalActionException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VoteOnProposalRequest` | `src/AmazonManagedBlockchain/Requests/Networks/VoteOnProposalRequest.cs` |
| `NetworksProposalsVotesRequest` | `src/AmazonManagedBlockchain/Models/NetworksProposalsVotesRequest.cs` |
| `VoteOnProposalError` | `src/AmazonManagedBlockchain/Errors/VoteOnProposalError.cs` |
| `IllegalActionException` | `src/AmazonManagedBlockchain/Models/IllegalActionException.cs` |
| `AccessDeniedException` | `src/AmazonManagedBlockchain/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonManagedBlockchain/Models/ResourceNotFoundException.cs` |

