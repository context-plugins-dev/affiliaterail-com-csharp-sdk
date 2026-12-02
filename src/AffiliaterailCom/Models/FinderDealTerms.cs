using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderDealTerms
{
    [JsonPropertyName("rate")]
    public required FinderDealRate Rate { get; init; }

    [JsonPropertyName("duration")]
    public required Duration Duration { get; init; }

    /// <summary>
    /// Step-ups by customers referred. At most 5.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tiers")]
    [MaxLength(5)]
    public IReadOnlyList<Tier>? Tiers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bonus_note")]
    [MaxLength(500)]
    public string? BonusNote { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gifting_note")]
    [MaxLength(500)]
    public string? GiftingNote { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
