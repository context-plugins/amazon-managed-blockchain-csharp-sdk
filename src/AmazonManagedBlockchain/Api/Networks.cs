using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonManagedBlockchain.Core;
using AmazonManagedBlockchain.Core.Exceptions;
using AmazonManagedBlockchain.Core.Models;
using AmazonManagedBlockchain.Core.Request;
using AmazonManagedBlockchain.Core.Response;
using AmazonManagedBlockchain.Errors;
using AmazonManagedBlockchain.Models;
using AmazonManagedBlockchain.Requests.Networks;

namespace AmazonManagedBlockchain.Api;

public sealed class Networks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Networks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateMemberOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMemberError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a member within a Managed Blockchain network. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<CreateMemberOutput> CreateMember(CreateMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/members"),
            [new TemplateParam("NetworkId", request.NetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMemberOutput>(),
            CreateMemberError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateNetworkOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateNetworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new blockchain network using Amazon Managed Blockchain. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<CreateNetworkOutput> CreateNetwork(CreateNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateNetworkOutput>(),
            CreateNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Node
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateNodeOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateNodeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a node on the specified blockchain network. Applies to Hyperledger Fabric and Ethereum.
    /// </remarks>
    public Task<CreateNodeOutput> CreateNode(CreateNodeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/nodes"),
            [new TemplateParam("NetworkId", request.NetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateNodeOutput>(),
            CreateNodeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Proposal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateProposalOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProposalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a proposal for a change to the network that other members of the network can vote on, for example, a proposal to add a new member to the network. Any member can create a proposal. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<CreateProposalOutput> CreateProposal(CreateProposalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/proposals"),
            [new TemplateParam("NetworkId", request.NetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateProposalOutput>(),
            CreateProposalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteMemberError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a member. Deleting a member removes the member and all associated resources from the network. DeleteMember can only be called for a specified MemberId if the principal performing the action is associated with the Amazon Web Services account that owns the member. In all other cases, the DeleteMember action is carried out as the result of an approved proposal to remove a member. If MemberId is the last member in a network specified by the last Amazon Web Services account, the network is deleted also. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteMember(DeleteMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/members/{MemberId}"),
            [new TemplateParam("NetworkId", request.NetworkId), new TemplateParam("MemberId", request.MemberId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteMemberError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Node
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteNodeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a node that your Amazon Web Services account owns. All data on the node is lost and cannot be recovered. Applies to Hyperledger Fabric and Ethereum.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteNode(DeleteNodeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/nodes/{NodeId}"),
            [new TemplateParam("NetworkId", request.NetworkId), new TemplateParam("NodeId", request.NodeId)],
            [new Param("memberId", request.MemberId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteNodeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMemberOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMemberError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed information about a member. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<GetMemberOutput> GetMember(GetMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/members/{MemberId}"),
            [new TemplateParam("NetworkId", request.NetworkId), new TemplateParam("MemberId", request.MemberId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMemberOutput>(),
            GetMemberError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetNetworkOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNetworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed information about a network. Applies to Hyperledger Fabric and Ethereum.
    /// </remarks>
    public Task<GetNetworkOutput> GetNetwork(GetNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}"),
            [new TemplateParam("NetworkId", request.NetworkId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNetworkOutput>(),
            GetNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Node
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetNodeOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNodeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed information about a node. Applies to Hyperledger Fabric and Ethereum.
    /// </remarks>
    public Task<GetNodeOutput> GetNode(GetNodeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/nodes/{NodeId}"),
            [new TemplateParam("NetworkId", request.NetworkId), new TemplateParam("NodeId", request.NodeId)],
            [new Param("memberId", request.MemberId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNodeOutput>(),
            GetNodeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Proposal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetProposalOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProposalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed information about a proposal. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<GetProposalOutput> GetProposal(GetProposalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/proposals/{ProposalId}"),
            [new TemplateParam("NetworkId", request.NetworkId), new TemplateParam("ProposalId", request.ProposalId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetProposalOutput>(),
            GetProposalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMembersOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMembersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of the members in a network and properties of their configurations. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<ListMembersOutput> ListMembers(ListMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/members"),
            [new TemplateParam("NetworkId", request.NetworkId)],
            [
                new Param("name", request.Name),
                new Param("status", request.Status),
                new Param("isOwned", request.IsOwned),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMembersOutput>(),
            ListMembersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Networks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworksOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about the networks in which the current Amazon Web Services account participates. Applies to Hyperledger Fabric and Ethereum.
    /// </remarks>
    public Task<ListNetworksOutput> ListNetworks(ListNetworksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks"),
            [],
            [
                new Param("name", request.Name),
                new Param("framework", request.Framework),
                new Param("status", request.Status),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNetworksOutput>(),
            ListNetworksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Nodes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNodesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNodesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about the nodes within a network. Applies to Hyperledger Fabric and Ethereum.
    /// </remarks>
    public Task<ListNodesOutput> ListNodes(ListNodesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/nodes"),
            [new TemplateParam("NetworkId", request.NetworkId)],
            [
                new Param("memberId", request.MemberId),
                new Param("status", request.Status),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNodesOutput>(),
            ListNodesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Proposal Votes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProposalVotesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProposalVotesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of votes for a specified proposal, including the value of each vote and the unique identifier of the member that cast the vote. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<ListProposalVotesOutput> ListProposalVotes(ListProposalVotesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/proposals/{ProposalId}/votes"),
            [new TemplateParam("NetworkId", request.NetworkId), new TemplateParam("ProposalId", request.ProposalId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProposalVotesOutput>(),
            ListProposalVotesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Proposals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProposalsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProposalsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of proposals for the network. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<ListProposalsOutput> ListProposals(ListProposalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/proposals"),
            [new TemplateParam("NetworkId", request.NetworkId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProposalsOutput>(),
            ListProposalsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateMemberError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a member configuration with new parameters. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateMember(UpdateMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/members/{MemberId}"),
            [new TemplateParam("NetworkId", request.NetworkId), new TemplateParam("MemberId", request.MemberId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateMemberError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Node
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateNodeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a node configuration with new parameters. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateNode(UpdateNodeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/nodes/{NodeId}"),
            [new TemplateParam("NetworkId", request.NetworkId), new TemplateParam("NodeId", request.NodeId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateNodeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Vote On Proposal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="VoteOnProposalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Casts a vote for a specified ProposalId on behalf of a member. The member to vote as, specified by VoterMemberId, must be in the same Amazon Web Services account as the principal that calls the action. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> VoteOnProposal(VoteOnProposalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/networks/{NetworkId}/proposals/{ProposalId}/votes"),
            [new TemplateParam("NetworkId", request.NetworkId), new TemplateParam("ProposalId", request.ProposalId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            VoteOnProposalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
