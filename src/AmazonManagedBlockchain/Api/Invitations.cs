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
using AmazonManagedBlockchain.Requests.Invitations;

namespace AmazonManagedBlockchain.Api;

public sealed class Invitations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Invitations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Invitations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListInvitationsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInvitationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all invitations for the current Amazon Web Services account. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<ListInvitationsOutput> ListInvitations(ListInvitationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invitations"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInvitationsOutput>(),
            ListInvitationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject Invitation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RejectInvitationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Rejects an invitation to join a network. This action can be called by a principal in an Amazon Web Services account that has received an invitation to create a member and join a network. Applies only to Hyperledger Fabric.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> RejectInvitation(RejectInvitationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invitations/{InvitationId}"),
            [new TemplateParam("InvitationId", request.InvitationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RejectInvitationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
