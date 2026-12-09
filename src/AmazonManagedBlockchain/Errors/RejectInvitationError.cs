using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using AmazonManagedBlockchain.Core.ErrorResponse;
using AmazonManagedBlockchain.Core.Models;
using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Errors;

public sealed class RejectInvitationError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<IllegalActionException> _illegalActionExceptionValue;

    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private RejectInvitationError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<IllegalActionException> illegalActionExceptionValue,
        Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _illegalActionExceptionValue = illegalActionExceptionValue;
        _mapOfJsonElementValue = mapOfJsonElementValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
    }

    private static RejectInvitationError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default);

    private static RejectInvitationError AsIllegalActionException(IllegalActionException value) =>
        new(default, Optional<IllegalActionException>.Some(value), default, default, default);

    private static RejectInvitationError AsMapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(default, default, Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value), default, default);

    private static RejectInvitationError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default);

    private static RejectInvitationError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetIllegalActionException([NotNullWhen(true)] out IllegalActionException? value) =>
        _illegalActionExceptionValue.TryGetValue(out value);

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<IllegalActionException, TResult> onIllegalActionException,
        Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetIllegalActionException(out var illegalActionExceptionValue) => onIllegalActionException(
                illegalActionExceptionValue),
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RejectInvitationError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<IllegalActionException> onIllegalActionException,
        Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetIllegalActionException(out var illegalActionExceptionValue)) onIllegalActionException(
            illegalActionExceptionValue);
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RejectInvitationError)} holds no value.");
    }

    private static Task<RejectInvitationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<IllegalActionException>().As(AsIllegalActionException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            429 or 500 => response.Json<IReadOnlyDictionary<string, JsonElement>>().As(AsMapOfJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RejectInvitationError> Response { get; } = new(Create);
}
