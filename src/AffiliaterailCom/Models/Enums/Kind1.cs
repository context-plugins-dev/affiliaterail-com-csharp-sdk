using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Kind1>))]
public sealed record Kind1 : OpenStringEnum<Kind1>
{
    private Kind1(string value) : base(value)
    {
    }

    public static readonly Kind1 Webhook = new("webhook");

    public static readonly Kind1 Slack = new("slack");

    public TResult Match<TResult>(Func<TResult> onWebhook, Func<TResult> onSlack, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Webhook => onWebhook(),
            _ when this == Slack => onSlack(),
            _ => otherwise(Value)
        };

    public void Match(Action onWebhook, Action onSlack, Action<string> otherwise)
    {
        if (this == Webhook) onWebhook();
        else if (this == Slack) onSlack();
        else otherwise(Value);
    }
}
