using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using AmazonManagedBlockchain.Core.ErrorResponse;
using AmazonManagedBlockchain.Core.Models;
using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Errors;

public sealed class UntagResourceError : ApiError
{
    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ResourceNotReadyException> _resourceNotReadyExceptionValue;

    private UntagResourceError(Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ResourceNotReadyException> resourceNotReadyExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _mapOfJsonElementValue = mapOfJsonElementValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _resourceNotReadyExceptionValue = resourceNotReadyExceptionValue;
    }

    private static UntagResourceError AsInvalidRequestException(InvalidRequestException value) =>
        new(Optional<InvalidRequestException>.Some(value), default, default, default, default);

    private static UntagResourceError AsMapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(default, Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value), default, default, default);

    private static UntagResourceError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static UntagResourceError AsResourceNotReadyException(ResourceNotReadyException value) =>
        new(default, default, default, Optional<ResourceNotReadyException>.Some(value), default);

    private static UntagResourceError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotReadyException([NotNullWhen(true)] out ResourceNotReadyException? value) =>
        _resourceNotReadyExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ResourceNotReadyException, TResult> onResourceNotReadyException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetResourceNotReadyException(
                out var resourceNotReadyExceptionValue) => onResourceNotReadyException(resourceNotReadyExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UntagResourceError)} holds no value.")
        };

    public void Match(Action<InvalidRequestException> onInvalidRequestException,
        Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ResourceNotReadyException> onResourceNotReadyException,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetResourceNotReadyException(out var resourceNotReadyExceptionValue)) onResourceNotReadyException(
            resourceNotReadyExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UntagResourceError)} holds no value.");
    }

    private static Task<UntagResourceError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ResourceNotReadyException>().As(AsResourceNotReadyException),
            500 => response.Json<IReadOnlyDictionary<string, JsonElement>>().As(AsMapOfJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UntagResourceError> Response { get; } = new(Create);
}
