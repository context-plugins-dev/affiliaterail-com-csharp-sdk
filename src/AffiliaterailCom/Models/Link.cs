using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record Link
{
    /// <summary>
    /// Prefixed id (<c>lnk_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?lnk_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "link";

    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [JsonPropertyName("partner_id")]
    [RegularExpression("^(sample_)?part_")]
    public required string PartnerId { get; init; }

    [JsonPropertyName("param")]
    public required string Param { get; init; }

    [JsonPropertyName("value")]
    public required string Value { get; init; }

    [JsonPropertyName("destination_url")]
    public required string DestinationUrl { get; init; }

    /// <summary>
    /// The destination with the tracking parameter applied
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }

    [JsonPropertyName("short_url")]
    public required string? ShortUrl { get; init; }

    [JsonPropertyName("short_slug")]
    public required string? ShortSlug { get; init; }

    [JsonPropertyName("short_domain")]
    public required string? ShortDomain { get; init; }

    [JsonPropertyName("label")]
    public required string? Label { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rate_override")]
    public object? RateOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stats")]
    public StatsAffiliaterailComLinksApi? Stats { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
