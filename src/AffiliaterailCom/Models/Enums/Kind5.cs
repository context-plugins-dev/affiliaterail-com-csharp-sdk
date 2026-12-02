using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Kind5>))]
public sealed record Kind5 : OpenStringEnum<Kind5>
{
    private Kind5(string value) : base(value)
    {
    }

    public static readonly Kind5 Lifetime = new("lifetime");

    public static readonly Kind5 Months = new("months");

    public static readonly Kind5 FirstPayment = new("first_payment");

    public TResult Match<TResult>(Func<TResult> onLifetime,
        Func<TResult> onMonths,
        Func<TResult> onFirstPayment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lifetime => onLifetime(),
            _ when this == Months => onMonths(),
            _ when this == FirstPayment => onFirstPayment(),
            _ => otherwise(Value)
        };

    public void Match(Action onLifetime, Action onMonths, Action onFirstPayment, Action<string> otherwise)
    {
        if (this == Lifetime) onLifetime();
        else if (this == Months) onMonths();
        else if (this == FirstPayment) onFirstPayment();
        else otherwise(Value);
    }
}
