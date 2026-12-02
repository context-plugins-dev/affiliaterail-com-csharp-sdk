using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>replies</c> (the default): every thread they've written on. <c>needs_reply</c>: their message is the latest and it's interested or a question. <c>snoozed</c>, or <c>all</c> for everything sent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<View2>))]
public sealed record View2 : OpenStringEnum<View2>
{
    private View2(string value) : base(value)
    {
    }

    public static readonly View2 Replies = new("replies");

    public static readonly View2 NeedsReply = new("needs_reply");

    public static readonly View2 Snoozed = new("snoozed");

    public static readonly View2 All = new("all");

    public TResult Match<TResult>(Func<TResult> onReplies,
        Func<TResult> onNeedsReply,
        Func<TResult> onSnoozed,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Replies => onReplies(),
            _ when this == NeedsReply => onNeedsReply(),
            _ when this == Snoozed => onSnoozed(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onReplies, Action onNeedsReply, Action onSnoozed, Action onAll, Action<string> otherwise)
    {
        if (this == Replies) onReplies();
        else if (this == NeedsReply) onNeedsReply();
        else if (this == Snoozed) onSnoozed();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
