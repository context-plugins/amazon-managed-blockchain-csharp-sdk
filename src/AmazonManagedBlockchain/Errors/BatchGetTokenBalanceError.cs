using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonManagedBlockchain.Core.ErrorResponse;
using AmazonManagedBlockchain.Core.Models;
using AmazonManagedBlockchain.Models;

namespace AmazonManagedBlockchain.Errors;

public sealed class BatchGetTokenBalanceError : ApiError
{
    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ManagedblockchainQueryAccessDeniedException> _managedblockchainQueryAccessDeniedExceptionValue;

    private readonly Optional<ManagedblockchainQueryResourceNotFoundException> _managedblockchainQueryResourceNotFoundExceptionValue;

    private readonly Optional<ManagedblockchainQueryThrottlingException> _managedblockchainQueryThrottlingExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private BatchGetTokenBalanceError(Optional<InternalServerException> internalServerExceptionValue,
        Optional<ManagedblockchainQueryAccessDeniedException> managedblockchainQueryAccessDeniedExceptionValue,
        Optional<ManagedblockchainQueryResourceNotFoundException> managedblockchainQueryResourceNotFoundExceptionValue,
        Optional<ManagedblockchainQueryThrottlingException> managedblockchainQueryThrottlingExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalServerExceptionValue = internalServerExceptionValue;
        _managedblockchainQueryAccessDeniedExceptionValue = managedblockchainQueryAccessDeniedExceptionValue;
        _managedblockchainQueryResourceNotFoundExceptionValue = managedblockchainQueryResourceNotFoundExceptionValue;
        _managedblockchainQueryThrottlingExceptionValue = managedblockchainQueryThrottlingExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static BatchGetTokenBalanceError AsInternalServerException(InternalServerException value) =>
        new(Optional<InternalServerException>.Some(value), default, default, default, default, default, default);

    private static BatchGetTokenBalanceError AsManagedblockchainQueryAccessDeniedException(ManagedblockchainQueryAccessDeniedException value) =>
        new(
            default,
            Optional<ManagedblockchainQueryAccessDeniedException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static BatchGetTokenBalanceError AsManagedblockchainQueryResourceNotFoundException(ManagedblockchainQueryResourceNotFoundException value) =>
        new(
            default,
            default,
            Optional<ManagedblockchainQueryResourceNotFoundException>.Some(value),
            default,
            default,
            default,
            default);

    private static BatchGetTokenBalanceError AsManagedblockchainQueryThrottlingException(ManagedblockchainQueryThrottlingException value) =>
        new(
            default,
            default,
            default,
            Optional<ManagedblockchainQueryThrottlingException>.Some(value),
            default,
            default,
            default);

    private static BatchGetTokenBalanceError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
        new(default, default, default, default, Optional<ServiceQuotaExceededException>.Some(value), default, default);

    private static BatchGetTokenBalanceError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static BatchGetTokenBalanceError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetManagedblockchainQueryAccessDeniedException([NotNullWhen(true)] out ManagedblockchainQueryAccessDeniedException? value) =>
        _managedblockchainQueryAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetManagedblockchainQueryResourceNotFoundException([NotNullWhen(true)] out ManagedblockchainQueryResourceNotFoundException? value) =>
        _managedblockchainQueryResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetManagedblockchainQueryThrottlingException([NotNullWhen(true)] out ManagedblockchainQueryThrottlingException? value) =>
        _managedblockchainQueryThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalServerException, TResult> onInternalServerException,
        Func<ManagedblockchainQueryAccessDeniedException, TResult> onManagedblockchainQueryAccessDeniedException,
        Func<ManagedblockchainQueryResourceNotFoundException, TResult> onManagedblockchainQueryResourceNotFoundException,
        Func<ManagedblockchainQueryThrottlingException, TResult> onManagedblockchainQueryThrottlingException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetManagedblockchainQueryAccessDeniedException(
                out var managedblockchainQueryAccessDeniedExceptionValue) => onManagedblockchainQueryAccessDeniedException(
                managedblockchainQueryAccessDeniedExceptionValue),
            _ when TryGetManagedblockchainQueryResourceNotFoundException(
                out var managedblockchainQueryResourceNotFoundExceptionValue) => onManagedblockchainQueryResourceNotFoundException(
                managedblockchainQueryResourceNotFoundExceptionValue),
            _ when TryGetManagedblockchainQueryThrottlingException(
                out var managedblockchainQueryThrottlingExceptionValue) => onManagedblockchainQueryThrottlingException(
                managedblockchainQueryThrottlingExceptionValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(BatchGetTokenBalanceError)} holds no value.")
        };

    public void Match(Action<InternalServerException> onInternalServerException,
        Action<ManagedblockchainQueryAccessDeniedException> onManagedblockchainQueryAccessDeniedException,
        Action<ManagedblockchainQueryResourceNotFoundException> onManagedblockchainQueryResourceNotFoundException,
        Action<ManagedblockchainQueryThrottlingException> onManagedblockchainQueryThrottlingException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetManagedblockchainQueryAccessDeniedException(
            out var managedblockchainQueryAccessDeniedExceptionValue)) onManagedblockchainQueryAccessDeniedException(
            managedblockchainQueryAccessDeniedExceptionValue);
        else if (TryGetManagedblockchainQueryResourceNotFoundException(
            out var managedblockchainQueryResourceNotFoundExceptionValue)) onManagedblockchainQueryResourceNotFoundException(
            managedblockchainQueryResourceNotFoundExceptionValue);
        else if (TryGetManagedblockchainQueryThrottlingException(
            out var managedblockchainQueryThrottlingExceptionValue)) onManagedblockchainQueryThrottlingException(
            managedblockchainQueryThrottlingExceptionValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BatchGetTokenBalanceError)} holds no value.");
    }

    private static Task<BatchGetTokenBalanceError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            402 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            403 => response.Json<ManagedblockchainQueryAccessDeniedException>().As(
                AsManagedblockchainQueryAccessDeniedException),
            404 => response.Json<ManagedblockchainQueryResourceNotFoundException>().As(
                AsManagedblockchainQueryResourceNotFoundException),
            429 => response.Json<ManagedblockchainQueryThrottlingException>().As(
                AsManagedblockchainQueryThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BatchGetTokenBalanceError> Response { get; } = new(Create);
}
