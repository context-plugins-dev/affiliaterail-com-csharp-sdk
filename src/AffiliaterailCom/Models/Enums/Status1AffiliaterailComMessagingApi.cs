using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status1AffiliaterailComMessagingApi>))]
public sealed record Status1AffiliaterailComMessagingApi : OpenStringEnum<Status1AffiliaterailComMessagingApi>
{
    private Status1AffiliaterailComMessagingApi(string value) : base(value)
    {
    }

    public static readonly Status1AffiliaterailComMessagingApi Active = new("active");

    public static readonly Status1AffiliaterailComMessagingApi Paused = new("paused");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onPaused, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Paused => onPaused(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onPaused, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Paused) onPaused();
        else otherwise(Value);
    }
}
