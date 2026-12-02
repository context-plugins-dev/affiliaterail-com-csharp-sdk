using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// Default: both
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status2>))]
public sealed record Status2 : OpenStringEnum<Status2>
{
    private Status2(string value) : base(value)
    {
    }

    public static readonly Status2 Approved = new("approved");

    public static readonly Status2 Pending = new("pending");

    public TResult Match<TResult>(Func<TResult> onApproved, Func<TResult> onPending, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approved => onApproved(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onApproved, Action onPending, Action<string> otherwise)
    {
        if (this == Approved) onApproved();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
