using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderBrandUpdate
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    [StringLength(1200, MinimumLength = 1)]
    public string? Summary { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("country")]
    [StringLength(2, MinimumLength = 2)]
    public string? Country { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("language")]
    [StringLength(2, MinimumLength = 2)]
    public string? Language { get; init; }

    /// <summary>
    /// Replaces the list. At most 10.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("competitors")]
    [MaxLength(10)]
    public IReadOnlyList<Competitor>? Competitors { get; init; }

    /// <summary>
    /// Replaces the list. At most 20.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keywords")]
    [MaxLength(20)]
    public IReadOnlyList<string>? Keywords { get; init; }

    /// <summary>
    /// Replaces the list. At most 20.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hashtags")]
    [MaxLength(20)]
    public IReadOnlyList<string>? Hashtags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targeting")]
    public FinderTargeting? Targeting { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
