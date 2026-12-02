using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Kind2>))]
public sealed record Kind2 : OpenStringEnum<Kind2>
{
    private Kind2(string value) : base(value)
    {
    }

    public static readonly Kind2 Website = new("website");

    public static readonly Kind2 Youtube = new("youtube");

    public static readonly Kind2 Instagram = new("instagram");

    public static readonly Kind2 Tiktok = new("tiktok");

    public static readonly Kind2 Newsletter = new("newsletter");

    public static readonly Kind2 Podcast = new("podcast");

    public TResult Match<TResult>(Func<TResult> onWebsite,
        Func<TResult> onYoutube,
        Func<TResult> onInstagram,
        Func<TResult> onTiktok,
        Func<TResult> onNewsletter,
        Func<TResult> onPodcast,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Website => onWebsite(),
            _ when this == Youtube => onYoutube(),
            _ when this == Instagram => onInstagram(),
            _ when this == Tiktok => onTiktok(),
            _ when this == Newsletter => onNewsletter(),
            _ when this == Podcast => onPodcast(),
            _ => otherwise(Value)
        };

    public void Match(Action onWebsite,
        Action onYoutube,
        Action onInstagram,
        Action onTiktok,
        Action onNewsletter,
        Action onPodcast,
        Action<string> otherwise)
    {
        if (this == Website) onWebsite();
        else if (this == Youtube) onYoutube();
        else if (this == Instagram) onInstagram();
        else if (this == Tiktok) onTiktok();
        else if (this == Newsletter) onNewsletter();
        else if (this == Podcast) onPodcast();
        else otherwise(Value);
    }
}
