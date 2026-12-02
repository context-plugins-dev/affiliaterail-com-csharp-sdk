using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Kind1AffiliaterailComRecruitAffiliatesAiApi>))]
public sealed record Kind1AffiliaterailComRecruitAffiliatesAiApi : OpenStringEnum<Kind1AffiliaterailComRecruitAffiliatesAiApi>
{
    private Kind1AffiliaterailComRecruitAffiliatesAiApi(string value) : base(value)
    {
    }

    public static readonly Kind1AffiliaterailComRecruitAffiliatesAiApi Email = new("email");

    public static readonly Kind1AffiliaterailComRecruitAffiliatesAiApi Search = new("search");

    public TResult Match<TResult>(Func<TResult> onEmail, Func<TResult> onSearch, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Email => onEmail(),
            _ when this == Search => onSearch(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmail, Action onSearch, Action<string> otherwise)
    {
        if (this == Email) onEmail();
        else if (this == Search) onSearch();
        else otherwise(Value);
    }
}
