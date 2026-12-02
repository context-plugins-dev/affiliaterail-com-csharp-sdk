using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderSegment
{
    /// <summary>
    /// Prefixed id (<c>fseg_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fseg_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "finder_segment";

    /// <summary>
    /// Prefixed id (<c>fbr_…</c>)
    /// </summary>
    [JsonPropertyName("brand_id")]
    [RegularExpression("^(sample_)?fbr_")]
    public required string BrandId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// pink, sky, lilac, mint or coral
    /// </summary>
    [JsonPropertyName("colour")]
    public required string? Colour { get; init; }

    /// <summary>
    /// The saved filter, as the app stores it. Null when it no longer reads, and then the segment matches nobody.
    /// </summary>
    [JsonPropertyName("filter")]
    public required IReadOnlyDictionary<string, object>? Filter { get; init; }

    /// <summary>
    /// Saved prospects in it now
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>
    /// How many of them have an email address
    /// </summary>
    [JsonPropertyName("with_email")]
    public required int WithEmail { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
