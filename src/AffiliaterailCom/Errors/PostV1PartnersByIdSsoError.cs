using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AffiliaterailCom.Core.ErrorResponse;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Errors;

public sealed class PostV1PartnersByIdSsoError : ApiError
{
    private readonly Optional<object> _anonymousObjectValue;

    private readonly Optional<Error> _errorValue;

    private PostV1PartnersByIdSsoError(Optional<object> anonymousObjectValue,
        Optional<Error> errorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _anonymousObjectValue = anonymousObjectValue;
        _errorValue = errorValue;
    }

    private static PostV1PartnersByIdSsoError AsAnonymousObject(object value) =>
        new(Optional<object>.Some(value), default, default);

    private static PostV1PartnersByIdSsoError AsError(Error value) =>
        new(default, Optional<Error>.Some(value), default);

    private static PostV1PartnersByIdSsoError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetAnonymousObject([NotNullWhen(true)] out object? value) =>
        _anonymousObjectValue.TryGetValue(out value);

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<object, TResult> onAnonymousObject,
        Func<Error, TResult> onError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAnonymousObject(out var anonymousObjectValue) => onAnonymousObject(anonymousObjectValue),
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(PostV1PartnersByIdSsoError)} holds no value.")
        };

    public void Match(Action<object> onAnonymousObject, Action<Error> onError, Action<RawError> otherwise)
    {
        if (TryGetAnonymousObject(out var anonymousObjectValue)) onAnonymousObject(anonymousObjectValue);
        else if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(PostV1PartnersByIdSsoError)} holds no value.");
    }

    private static Task<PostV1PartnersByIdSsoError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 403 or 404 or 422 or 429 => response.Json<Error>().As(AsError),
            501 => response.Json<object>().As(AsAnonymousObject),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PostV1PartnersByIdSsoError> Response { get; } = new(Create);
}
