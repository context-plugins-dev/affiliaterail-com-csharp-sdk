using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>refunded</c> is written by the refund itself
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status2AffiliaterailComCustomersApi>))]
public sealed record Status2AffiliaterailComCustomersApi : OpenStringEnum<Status2AffiliaterailComCustomersApi>
{
    private Status2AffiliaterailComCustomersApi(string value) : base(value)
    {
    }

    public static readonly Status2AffiliaterailComCustomersApi Lead = new("lead");

    public static readonly Status2AffiliaterailComCustomersApi Trial = new("trial");

    public static readonly Status2AffiliaterailComCustomersApi Active = new("active");

    public static readonly Status2AffiliaterailComCustomersApi Cancelled = new("cancelled");

    public static readonly Status2AffiliaterailComCustomersApi Suspended = new("suspended");

    public TResult Match<TResult>(Func<TResult> onLead,
        Func<TResult> onTrial,
        Func<TResult> onActive,
        Func<TResult> onCancelled,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lead => onLead(),
            _ when this == Trial => onTrial(),
            _ when this == Active => onActive(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onLead,
        Action onTrial,
        Action onActive,
        Action onCancelled,
        Action onSuspended,
        Action<string> otherwise)
    {
        if (this == Lead) onLead();
        else if (this == Trial) onTrial();
        else if (this == Active) onActive();
        else if (this == Cancelled) onCancelled();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
