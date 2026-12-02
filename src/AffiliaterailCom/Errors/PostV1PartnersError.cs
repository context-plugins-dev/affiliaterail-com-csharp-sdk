using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AffiliaterailCom.Core.ErrorResponse;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Errors;

public sealed class PostV1PartnersError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private readonly Optional<V1Partners409Error1> _v1Partners409Error1Value;

    private PostV1PartnersError(Optional<Error> errorValue,
        Optional<V1Partners409Error1> v1Partners409Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
        _v1Partners409Error1Value = v1Partners409Error1Value;
    }

    private static PostV1PartnersError AsError(Error value) => new(Optional<Error>.Some(value), default, default);

    private static PostV1PartnersError AsV1Partners409Error1(V1Partners409Error1 value) =>
        new(default, Optional<V1Partners409Error1>.Some(value), default);

    private static PostV1PartnersError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetV1Partners409Error1([NotNullWhen(true)] out V1Partners409Error1? value) =>
        _v1Partners409Error1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error, TResult> onError,
        Func<V1Partners409Error1, TResult> onV1Partners409Error1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetV1Partners409Error1(out var v1Partners409Error1Value) => onV1Partners409Error1(
                v1Partners409Error1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(PostV1PartnersError)} holds no value.")
        };

    public void Match(Action<Error> onError,
        Action<V1Partners409Error1> onV1Partners409Error1,
        Action<RawError> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetV1Partners409Error1(out var v1Partners409Error1Value)) onV1Partners409Error1(
            v1Partners409Error1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(PostV1PartnersError)} holds no value.");
    }

    private static Task<PostV1PartnersError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 403 or 404 or 422 or 429 => response.Json<Error>().As(AsError),
            409 => response.Json<V1Partners409Error1>().As(AsV1Partners409Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PostV1PartnersError> Response { get; } = new(Create);
}
