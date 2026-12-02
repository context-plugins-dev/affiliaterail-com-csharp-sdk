using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderCloneProfileBody
{
    /// <summary>
    /// Two to six things they make content about, in the words a viewer would search. Each one becomes a website and a YouTube search.
    /// </summary>
    [JsonPropertyName("topics")]
    [MaxLength(6)]
    public required IReadOnlyList<string> Topics { get; init; }

    /// <summary>
    /// Who watches or reads them, in one line
    /// </summary>
    [JsonPropertyName("audience")]
    [MaxLength(200)]
    public required string Audience { get; init; }

    /// <summary>
    /// Reviews, tutorials, comparisons and so on
    /// </summary>
    [JsonPropertyName("formats")]
    [MaxLength(5)]
    public required IReadOnlyList<string> Formats { get; init; }

    [JsonPropertyName("platforms")]
    public required IReadOnlyList<Platform> Platforms { get; init; }

    /// <summary>
    /// Brands they already promote. The search also looks for others who promote them.
    /// </summary>
    [JsonPropertyName("brands")]
    [MaxLength(8)]
    public required IReadOnlyList<Brand> Brands { get; init; }

    /// <summary>
    /// nano is under 10k followers, micro 10k to 100k, mid 100k to 1m, macro over 1m
    /// </summary>
    [JsonPropertyName("size_band")]
    public required SizeBand SizeBand { get; init; }

    /// <summary>
    /// Two-letter language code
    /// </summary>
    [JsonPropertyName("language")]
    [StringLength(2, MinimumLength = 2)]
    public required string Language { get; init; }

    /// <summary>
    /// Without the #. Each one becomes an Instagram and TikTok search.
    /// </summary>
    [JsonPropertyName("hashtags")]
    [MaxLength(5)]
    public required IReadOnlyList<string> Hashtags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
