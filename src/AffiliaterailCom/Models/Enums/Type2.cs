using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type2>))]
public sealed record Type2 : OpenStringEnum<Type2>
{
    private Type2(string value) : base(value)
    {
    }

    public static readonly Type2 Topic = new("topic");

    public static readonly Type2 Competitor = new("competitor");

    public static readonly Type2 Lookalike = new("lookalike");

    public static readonly Type2 CloneMember = new("clone");

    public TResult Match<TResult>(Func<TResult> onTopic,
        Func<TResult> onCompetitor,
        Func<TResult> onLookalike,
        Func<TResult> onCloneMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Topic => onTopic(),
            _ when this == Competitor => onCompetitor(),
            _ when this == Lookalike => onLookalike(),
            _ when this == CloneMember => onCloneMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onTopic,
        Action onCompetitor,
        Action onLookalike,
        Action onCloneMember,
        Action<string> otherwise)
    {
        if (this == Topic) onTopic();
        else if (this == Competitor) onCompetitor();
        else if (this == Lookalike) onLookalike();
        else if (this == CloneMember) onCloneMember();
        else otherwise(Value);
    }
}
