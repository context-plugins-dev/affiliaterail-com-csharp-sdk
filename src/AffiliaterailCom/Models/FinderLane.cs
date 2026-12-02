using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderLane
{
    /// <summary>
    /// Prefixed id (<c>fpln_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fpln_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "finder_lane";

    /// <summary>
    /// Prefixed id (<c>fbr_…</c>)
    /// </summary>
    [JsonPropertyName("brand_id")]
    [RegularExpression("^(sample_)?fbr_")]
    public required string BrandId { get; init; }

    [JsonPropertyName("stage")]
    public required Stage Stage { get; init; }

    [JsonPropertyName("label")]
    public required string Label { get; init; }

    /// <summary>
    /// Order inside its stage, from 0
    /// </summary>
    [JsonPropertyName("position")]
    public required int Position { get; init; }

    [JsonPropertyName("colour")]
    public required string? Colour { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
