using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Core.Validation.Attributes;
using AffiliaterailCom.Models.AnyOf;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Branch1
{
    /// <summary>
    /// Prefixed id (<c>flb_…</c>)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?flb_")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <summary>
    /// A comparison <c>{ field, op, value }</c> or a group <c>{ all: [...] }</c>, <c>{ any: [...] }</c>, <c>{ not: ... }</c>. Numeric ranges are inclusive.
    /// </summary>
    [JsonPropertyName("conditions")]
    public required Condition4 Conditions { get; init; }

    [JsonPropertyName("rate_type")]
    public required RateType RateType { get; init; }

    [JsonPropertyName("rate_value")]
    [Minimum(0)]
    public required int RateValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
