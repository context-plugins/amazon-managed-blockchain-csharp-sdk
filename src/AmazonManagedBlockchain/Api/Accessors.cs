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
using AmazonManagedBlockchain.Requests.Accessors;

namespace AmazonManagedBlockchain.Api;

public sealed class Accessors
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Accessors(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Accessor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAccessorOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAccessorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new accessor for use with Amazon Managed Blockchain service that supports token based access. The accessor contains information required for token based access.
    /// </remarks>
    public Task<CreateAccessorOutput> CreateAccessor(CreateAccessorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accessors"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAccessorOutput>(),
            CreateAccessorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Accessor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAccessorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an accessor that your Amazon Web Services account owns. An accessor object is a container that has the information required for token based access to your Ethereum nodes including, the BILLING_TOKEN. After an accessor is deleted, the status of the accessor changes from AVAILABLE to PENDING_DELETION. An accessor in the PENDING_DELETION state can’t be used for new WebSocket requests or HTTP requests. However, WebSocket connections that were initiated while the accessor was in the AVAILABLE state remain open until they expire (up to 2 hours).
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAccessor(DeleteAccessorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accessors/{AccessorId}"),
            [new TemplateParam("AccessorId", request.AccessorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAccessorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Accessor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAccessorOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed information about an accessor. An accessor object is a container that has the information required for token based access to your Ethereum nodes.
    /// </remarks>
    public Task<GetAccessorOutput> GetAccessor(GetAccessorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accessors/{AccessorId}"),
            [new TemplateParam("AccessorId", request.AccessorId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAccessorOutput>(),
            GetAccessorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Accessors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAccessorsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAccessorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of the accessors and their properties. Accessor objects are containers that have the information required for token based access to your Ethereum nodes.
    /// </remarks>
    public Task<ListAccessorsOutput> ListAccessors(ListAccessorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accessors"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("networkType", request.NetworkType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAccessorsOutput>(),
            ListAccessorsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
