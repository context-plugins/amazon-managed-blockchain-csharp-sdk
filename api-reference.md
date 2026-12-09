# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonManagedBlockchainClient](src/AmazonManagedBlockchain/AmazonManagedBlockchainClient.cs)

## Accessors

> Source: [Accessors](src/AmazonManagedBlockchain/Api/Accessors.cs)

<details>
<summary><code>Task&lt;CreateAccessorOutput&gt; CreateAccessor(CreateAccessorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new accessor for use with Amazon Managed Blockchain service that supports token based access. The accessor contains information required for token based access.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accessors.CreateAccessor(new CreateAccessorRequest());
    // TODO: Handle 'response' of type CreateAccessorOutput
}
catch (ApiException<CreateAccessorError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccessorRequest](src/AmazonManagedBlockchain/Requests/Accessors/CreateAccessorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAccessorOutput](src/AmazonManagedBlockchain/Models/CreateAccessorOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[CreateAccessorError](src/AmazonManagedBlockchain/Errors/CreateAccessorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAccessor(DeleteAccessorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an accessor that your Amazon Web Services account owns. An accessor object is a container that has the information required for token based access to your Ethereum nodes including, the BILLING_TOKEN. After an accessor is deleted, the status of the accessor changes from AVAILABLE to PENDING_DELETION. An accessor in the PENDING_DELETION state can’t be used for new WebSocket requests or HTTP requests. However, WebSocket connections that were initiated while the accessor was in the AVAILABLE state remain open until they expire (up to 2 hours).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accessors.DeleteAccessor(new DeleteAccessorRequest
    {
        AccessorId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAccessorError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessorRequest](src/AmazonManagedBlockchain/Requests/Accessors/DeleteAccessorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessorError](src/AmazonManagedBlockchain/Errors/DeleteAccessorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAccessorOutput&gt; GetAccessor(GetAccessorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about an accessor. An accessor object is a container that has the information required for token based access to your Ethereum nodes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accessors.GetAccessor(new GetAccessorRequest { AccessorId = "some example string" });
    // TODO: Handle 'response' of type GetAccessorOutput
}
catch (ApiException<GetAccessorError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessorRequest](src/AmazonManagedBlockchain/Requests/Accessors/GetAccessorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAccessorOutput](src/AmazonManagedBlockchain/Models/GetAccessorOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[GetAccessorError](src/AmazonManagedBlockchain/Errors/GetAccessorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAccessorsOutput&gt; ListAccessors(ListAccessorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the accessors and their properties. Accessor objects are containers that have the information required for token based access to your Ethereum nodes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accessors.ListAccessors(new ListAccessorsRequest());
    // TODO: Handle 'response' of type ListAccessorsOutput
}
catch (ApiException<ListAccessorsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccessorsRequest](src/AmazonManagedBlockchain/Requests/Accessors/ListAccessorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccessorsOutput](src/AmazonManagedBlockchain/Models/ListAccessorsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListAccessorsError](src/AmazonManagedBlockchain/Errors/ListAccessorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Invitations

> Source: [Invitations](src/AmazonManagedBlockchain/Api/Invitations.cs)

<details>
<summary><code>Task&lt;ListInvitationsOutput&gt; ListInvitations(ListInvitationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all invitations for the current Amazon Web Services account. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invitations.ListInvitations(new ListInvitationsRequest());
    // TODO: Handle 'response' of type ListInvitationsOutput
}
catch (ApiException<ListInvitationsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInvitationsRequest](src/AmazonManagedBlockchain/Requests/Invitations/ListInvitationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInvitationsOutput](src/AmazonManagedBlockchain/Models/ListInvitationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListInvitationsError](src/AmazonManagedBlockchain/Errors/ListInvitationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RejectInvitation(RejectInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rejects an invitation to join a network. This action can be called by a principal in an Amazon Web Services account that has received an invitation to create a member and join a network. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invitations.RejectInvitation(new RejectInvitationRequest
    {
        InvitationId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RejectInvitationError> ex)
{
    if (ex.Error.TryGetIllegalActionException(out var error))
    {
        // TODO: Handle 'error' of type IllegalActionException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectInvitationRequest](src/AmazonManagedBlockchain/Requests/Invitations/RejectInvitationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[RejectInvitationError](src/AmazonManagedBlockchain/Errors/RejectInvitationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Networks

> Source: [Networks](src/AmazonManagedBlockchain/Api/Networks.cs)

<details>
<summary><code>Task&lt;CreateMemberOutput&gt; CreateMember(CreateMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a member within a Managed Blockchain network. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.CreateMember(new CreateMemberRequest { NetworkId = "some example string" });
    // TODO: Handle 'response' of type CreateMemberOutput
}
catch (ApiException<CreateMemberError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMemberRequest](src/AmazonManagedBlockchain/Requests/Networks/CreateMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMemberOutput](src/AmazonManagedBlockchain/Models/CreateMemberOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[CreateMemberError](src/AmazonManagedBlockchain/Errors/CreateMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateNetworkOutput&gt; CreateNetwork(CreateNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new blockchain network using Amazon Managed Blockchain. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.CreateNetwork(new CreateNetworkRequest());
    // TODO: Handle 'response' of type CreateNetworkOutput
}
catch (ApiException<CreateNetworkError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateNetworkRequest](src/AmazonManagedBlockchain/Requests/Networks/CreateNetworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateNetworkOutput](src/AmazonManagedBlockchain/Models/CreateNetworkOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[CreateNetworkError](src/AmazonManagedBlockchain/Errors/CreateNetworkError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateNodeOutput&gt; CreateNode(CreateNodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a node on the specified blockchain network. Applies to Hyperledger Fabric and Ethereum.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.CreateNode(new CreateNodeRequest { NetworkId = "some example string" });
    // TODO: Handle 'response' of type CreateNodeOutput
}
catch (ApiException<CreateNodeError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateNodeRequest](src/AmazonManagedBlockchain/Requests/Networks/CreateNodeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateNodeOutput](src/AmazonManagedBlockchain/Models/CreateNodeOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[CreateNodeError](src/AmazonManagedBlockchain/Errors/CreateNodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateProposalOutput&gt; CreateProposal(CreateProposalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a proposal for a change to the network that other members of the network can vote on, for example, a proposal to add a new member to the network. Any member can create a proposal. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.CreateProposal(new CreateProposalRequest
    {
        NetworkId = "some example string",
    });
    // TODO: Handle 'response' of type CreateProposalOutput
}
catch (ApiException<CreateProposalError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProposalRequest](src/AmazonManagedBlockchain/Requests/Networks/CreateProposalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProposalOutput](src/AmazonManagedBlockchain/Models/CreateProposalOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[CreateProposalError](src/AmazonManagedBlockchain/Errors/CreateProposalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteMember(DeleteMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a member. Deleting a member removes the member and all associated resources from the network. DeleteMember can only be called for a specified MemberId if the principal performing the action is associated with the Amazon Web Services account that owns the member. In all other cases, the DeleteMember action is carried out as the result of an approved proposal to remove a member. If MemberId is the last member in a network specified by the last Amazon Web Services account, the network is deleted also. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.DeleteMember(new DeleteMemberRequest
    {
        NetworkId = "some example string",
        MemberId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteMemberError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMemberRequest](src/AmazonManagedBlockchain/Requests/Networks/DeleteMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[DeleteMemberError](src/AmazonManagedBlockchain/Errors/DeleteMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteNode(DeleteNodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a node that your Amazon Web Services account owns. All data on the node is lost and cannot be recovered. Applies to Hyperledger Fabric and Ethereum.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.DeleteNode(new DeleteNodeRequest
    {
        NetworkId = "some example string",
        NodeId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteNodeError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteNodeRequest](src/AmazonManagedBlockchain/Requests/Networks/DeleteNodeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[DeleteNodeError](src/AmazonManagedBlockchain/Errors/DeleteNodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMemberOutput&gt; GetMember(GetMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about a member. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.GetMember(new GetMemberRequest
    {
        NetworkId = "some example string",
        MemberId = "some example string",
    });
    // TODO: Handle 'response' of type GetMemberOutput
}
catch (ApiException<GetMemberError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMemberRequest](src/AmazonManagedBlockchain/Requests/Networks/GetMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMemberOutput](src/AmazonManagedBlockchain/Models/GetMemberOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[GetMemberError](src/AmazonManagedBlockchain/Errors/GetMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetNetworkOutput&gt; GetNetwork(GetNetworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about a network. Applies to Hyperledger Fabric and Ethereum.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.GetNetwork(new GetNetworkRequest { NetworkId = "some example string" });
    // TODO: Handle 'response' of type GetNetworkOutput
}
catch (ApiException<GetNetworkError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNetworkRequest](src/AmazonManagedBlockchain/Requests/Networks/GetNetworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNetworkOutput](src/AmazonManagedBlockchain/Models/GetNetworkOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[GetNetworkError](src/AmazonManagedBlockchain/Errors/GetNetworkError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetNodeOutput&gt; GetNode(GetNodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about a node. Applies to Hyperledger Fabric and Ethereum.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.GetNode(new GetNodeRequest
    {
        NetworkId = "some example string",
        NodeId = "some example string",
    });
    // TODO: Handle 'response' of type GetNodeOutput
}
catch (ApiException<GetNodeError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNodeRequest](src/AmazonManagedBlockchain/Requests/Networks/GetNodeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNodeOutput](src/AmazonManagedBlockchain/Models/GetNodeOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[GetNodeError](src/AmazonManagedBlockchain/Errors/GetNodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetProposalOutput&gt; GetProposal(GetProposalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about a proposal. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.GetProposal(new GetProposalRequest
    {
        NetworkId = "some example string",
        ProposalId = "some example string",
    });
    // TODO: Handle 'response' of type GetProposalOutput
}
catch (ApiException<GetProposalError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProposalRequest](src/AmazonManagedBlockchain/Requests/Networks/GetProposalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProposalOutput](src/AmazonManagedBlockchain/Models/GetProposalOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[GetProposalError](src/AmazonManagedBlockchain/Errors/GetProposalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMembersOutput&gt; ListMembers(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the members in a network and properties of their configurations. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.ListMembers(new ListMembersRequest { NetworkId = "some example string" });
    // TODO: Handle 'response' of type ListMembersOutput
}
catch (ApiException<ListMembersError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMembersRequest](src/AmazonManagedBlockchain/Requests/Networks/ListMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMembersOutput](src/AmazonManagedBlockchain/Models/ListMembersOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListMembersError](src/AmazonManagedBlockchain/Errors/ListMembersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworksOutput&gt; ListNetworks(ListNetworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the networks in which the current Amazon Web Services account participates. Applies to Hyperledger Fabric and Ethereum.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.ListNetworks(new ListNetworksRequest());
    // TODO: Handle 'response' of type ListNetworksOutput
}
catch (ApiException<ListNetworksError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworksRequest](src/AmazonManagedBlockchain/Requests/Networks/ListNetworksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworksOutput](src/AmazonManagedBlockchain/Models/ListNetworksOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListNetworksError](src/AmazonManagedBlockchain/Errors/ListNetworksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNodesOutput&gt; ListNodes(ListNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the nodes within a network. Applies to Hyperledger Fabric and Ethereum.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.ListNodes(new ListNodesRequest { NetworkId = "some example string" });
    // TODO: Handle 'response' of type ListNodesOutput
}
catch (ApiException<ListNodesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNodesRequest](src/AmazonManagedBlockchain/Requests/Networks/ListNodesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNodesOutput](src/AmazonManagedBlockchain/Models/ListNodesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListNodesError](src/AmazonManagedBlockchain/Errors/ListNodesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProposalVotesOutput&gt; ListProposalVotes(ListProposalVotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the list of votes for a specified proposal, including the value of each vote and the unique identifier of the member that cast the vote. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.ListProposalVotes(new ListProposalVotesRequest
    {
        NetworkId = "some example string",
        ProposalId = "some example string",
    });
    // TODO: Handle 'response' of type ListProposalVotesOutput
}
catch (ApiException<ListProposalVotesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProposalVotesRequest](src/AmazonManagedBlockchain/Requests/Networks/ListProposalVotesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProposalVotesOutput](src/AmazonManagedBlockchain/Models/ListProposalVotesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListProposalVotesError](src/AmazonManagedBlockchain/Errors/ListProposalVotesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProposalsOutput&gt; ListProposals(ListProposalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of proposals for the network. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.ListProposals(new ListProposalsRequest { NetworkId = "some example string" });
    // TODO: Handle 'response' of type ListProposalsOutput
}
catch (ApiException<ListProposalsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProposalsRequest](src/AmazonManagedBlockchain/Requests/Networks/ListProposalsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProposalsOutput](src/AmazonManagedBlockchain/Models/ListProposalsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListProposalsError](src/AmazonManagedBlockchain/Errors/ListProposalsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateMember(UpdateMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a member configuration with new parameters. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.UpdateMember(new UpdateMemberRequest
    {
        NetworkId = "some example string",
        MemberId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateMemberError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMemberRequest](src/AmazonManagedBlockchain/Requests/Networks/UpdateMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[UpdateMemberError](src/AmazonManagedBlockchain/Errors/UpdateMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateNode(UpdateNodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a node configuration with new parameters. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.UpdateNode(new UpdateNodeRequest
    {
        NetworkId = "some example string",
        NodeId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateNodeError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateNodeRequest](src/AmazonManagedBlockchain/Requests/Networks/UpdateNodeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[UpdateNodeError](src/AmazonManagedBlockchain/Errors/UpdateNodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; VoteOnProposal(VoteOnProposalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Casts a vote for a specified ProposalId on behalf of a member. The member to vote as, specified by VoterMemberId, must be in the same Amazon Web Services account as the principal that calls the action. Applies only to Hyperledger Fabric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Networks.VoteOnProposal(new VoteOnProposalRequest
    {
        NetworkId = "some example string",
        ProposalId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<VoteOnProposalError> ex)
{
    if (ex.Error.TryGetIllegalActionException(out var error))
    {
        // TODO: Handle 'error' of type IllegalActionException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VoteOnProposalRequest](src/AmazonManagedBlockchain/Requests/Networks/VoteOnProposalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[VoteOnProposalError](src/AmazonManagedBlockchain/Errors/VoteOnProposalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonManagedBlockchain/Api/Operations.cs)

<details>
<summary><code>Task&lt;BatchGetTokenBalanceOutput&gt; BatchGetTokenBalance(BatchGetTokenBalanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the token balance for a batch of tokens by using the BatchGetTokenBalance action for every token in the request. Only the native tokens BTC and ETH, and the ERC-20, ERC-721, and ERC 1155 token standards are supported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetTokenBalance(new BatchGetTokenBalanceOperationRequest());
    // TODO: Handle 'response' of type BatchGetTokenBalanceOutput
}
catch (ApiException<BatchGetTokenBalanceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetTokenBalanceOperationRequest](src/AmazonManagedBlockchain/Requests/Operations/BatchGetTokenBalanceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetTokenBalanceOutput](src/AmazonManagedBlockchain/Models/BatchGetTokenBalanceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[BatchGetTokenBalanceError](src/AmazonManagedBlockchain/Errors/BatchGetTokenBalanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAssetContractOutput&gt; GetAssetContract(GetAssetContractOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the information about a specific contract deployed on the blockchain. The Bitcoin blockchain networks do not support this operation. Metadata is currently only available for some ERC-20 contracts. Metadata will be available for additional contracts in the future.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetAssetContract(new GetAssetContractOperationRequest());
    // TODO: Handle 'response' of type GetAssetContractOutput
}
catch (ApiException<GetAssetContractError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAssetContractOperationRequest](src/AmazonManagedBlockchain/Requests/Operations/GetAssetContractOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAssetContractOutput](src/AmazonManagedBlockchain/Models/GetAssetContractOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[GetAssetContractError](src/AmazonManagedBlockchain/Errors/GetAssetContractError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTokenBalanceOutput&gt; GetTokenBalance(GetTokenBalanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the balance of a specific token, including native tokens, for a given address (wallet or contract) on the blockchain. Only the native tokens BTC and ETH, and the ERC-20, ERC-721, and ERC 1155 token standards are supported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetTokenBalance(new GetTokenBalanceRequest());
    // TODO: Handle 'response' of type GetTokenBalanceOutput
}
catch (ApiException<GetTokenBalanceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTokenBalanceRequest](src/AmazonManagedBlockchain/Requests/Operations/GetTokenBalanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTokenBalanceOutput](src/AmazonManagedBlockchain/Models/GetTokenBalanceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[GetTokenBalanceError](src/AmazonManagedBlockchain/Errors/GetTokenBalanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTransactionOutput&gt; GetTransaction(GetTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of a transaction. This action will return transaction details for all transactions that are confirmed on the blockchain, even if they have not reached finality.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetTransaction(new GetTransactionOperationRequest());
    // TODO: Handle 'response' of type GetTransactionOutput
}
catch (ApiException<GetTransactionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTransactionOperationRequest](src/AmazonManagedBlockchain/Requests/Operations/GetTransactionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTransactionOutput](src/AmazonManagedBlockchain/Models/GetTransactionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[GetTransactionError](src/AmazonManagedBlockchain/Errors/GetTransactionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetContractsOutput&gt; ListAssetContracts(ListAssetContractsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the contracts for a given contract type deployed by an address (either a contract address or a wallet address). The Bitcoin blockchain networks do not support this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAssetContracts(new ListAssetContractsOperationRequest());
    // TODO: Handle 'response' of type ListAssetContractsOutput
}
catch (ApiException<ListAssetContractsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetContractsOperationRequest](src/AmazonManagedBlockchain/Requests/Operations/ListAssetContractsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetContractsOutput](src/AmazonManagedBlockchain/Models/ListAssetContractsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListAssetContractsError](src/AmazonManagedBlockchain/Errors/ListAssetContractsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFilteredTransactionEventsOutput&gt; ListFilteredTransactionEvents(ListFilteredTransactionEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the transaction events for an address on the blockchain. This operation is only supported on the Bitcoin networks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListFilteredTransactionEvents(
        new ListFilteredTransactionEventsOperationRequest());
    // TODO: Handle 'response' of type ListFilteredTransactionEventsOutput
}
catch (ApiException<ListFilteredTransactionEventsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFilteredTransactionEventsOperationRequest](src/AmazonManagedBlockchain/Requests/Operations/ListFilteredTransactionEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFilteredTransactionEventsOutput](src/AmazonManagedBlockchain/Models/ListFilteredTransactionEventsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListFilteredTransactionEventsError](src/AmazonManagedBlockchain/Errors/ListFilteredTransactionEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTokenBalancesOutput&gt; ListTokenBalances(ListTokenBalancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This action returns the following for a given blockchain network: Lists all token balances owned by an address (either a contract address or a wallet address). Lists all token balances for all tokens created by a contract. Lists all token balances for a given token. You must always specify the network property of the tokenFilter when using this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListTokenBalances(new ListTokenBalancesOperationRequest());
    // TODO: Handle 'response' of type ListTokenBalancesOutput
}
catch (ApiException<ListTokenBalancesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTokenBalancesOperationRequest](src/AmazonManagedBlockchain/Requests/Operations/ListTokenBalancesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTokenBalancesOutput](src/AmazonManagedBlockchain/Models/ListTokenBalancesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListTokenBalancesError](src/AmazonManagedBlockchain/Errors/ListTokenBalancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTransactionEventsOutput&gt; ListTransactionEvents(ListTransactionEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the transaction events for a transaction This action will return transaction details for all transactions that are confirmed on the blockchain, even if they have not reached finality.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListTransactionEvents(new ListTransactionEventsOperationRequest());
    // TODO: Handle 'response' of type ListTransactionEventsOutput
}
catch (ApiException<ListTransactionEventsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTransactionEventsOperationRequest](src/AmazonManagedBlockchain/Requests/Operations/ListTransactionEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTransactionEventsOutput](src/AmazonManagedBlockchain/Models/ListTransactionEventsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListTransactionEventsError](src/AmazonManagedBlockchain/Errors/ListTransactionEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTransactionsOutput&gt; ListTransactions(ListTransactionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the transaction events for a transaction.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListTransactions(new ListTransactionsOperationRequest());
    // TODO: Handle 'response' of type ListTransactionsOutput
}
catch (ApiException<ListTransactionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTransactionsOperationRequest](src/AmazonManagedBlockchain/Requests/Operations/ListTransactionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTransactionsOutput](src/AmazonManagedBlockchain/Models/ListTransactionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListTransactionsError](src/AmazonManagedBlockchain/Errors/ListTransactionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonManagedBlockchain/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of tags for the specified resource. Each tag consists of a key and optional value. For more information about tags, see Tagging Resources in the Amazon Managed Blockchain Ethereum Developer Guide, or Tagging Resources in the Amazon Managed Blockchain Hyperledger Fabric Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonManagedBlockchain/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonManagedBlockchain/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonManagedBlockchain/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or overwrites the specified tags for the specified Amazon Managed Blockchain resource. Each tag consists of a key and optional value. When you specify a tag key that already exists, the tag value is overwritten with the new value. Use UntagResource to remove tag keys. A resource can have up to 50 tags. If you try to create more than 50 tags for a resource, your request fails and returns an error. For more information about tags, see Tagging Resources in the Amazon Managed Blockchain Ethereum Developer Guide, or Tagging Resources in the Amazon Managed Blockchain Hyperledger Fabric Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonManagedBlockchain/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonManagedBlockchain/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from the Amazon Managed Blockchain resource. For more information about tags, see Tagging Resources in the Amazon Managed Blockchain Ethereum Developer Guide, or Tagging Resources in the Amazon Managed Blockchain Hyperledger Fabric Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonManagedBlockchain/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonManagedBlockchain/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonManagedBlockchain/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

