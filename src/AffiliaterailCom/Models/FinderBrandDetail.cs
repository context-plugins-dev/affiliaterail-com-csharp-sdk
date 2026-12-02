using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderBrandDetail
{
    /// <summary>
    /// Prefixed id (<c>fbr_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fbr_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "finder_brand";

    [JsonPropertyName("domain")]
    public required string Domain { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("country")]
    [StringLength(2, MinimumLength = 2)]
    public required string Country { get; init; }

    [JsonPropertyName("language")]
    public required string Language { get; init; }

    [JsonPropertyName("summary")]
    public required string Summary { get; init; }

    [JsonPropertyName("competitors")]
    public required IReadOnlyList<FinderCompetitor> Competitors { get; init; }

    [JsonPropertyName("keywords")]
    public required IReadOnlyList<string> Keywords { get; init; }

    [JsonPropertyName("hashtags")]
    public required IReadOnlyList<string> Hashtags { get; init; }

    [JsonPropertyName("targeting")]
    public required FinderTargeting Targeting { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("onboarding_completed_at")]
    public required DateTimeOffset? OnboardingCompletedAt { get; init; }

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

    [JsonPropertyName("scans")]
    public required Scans Scans { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
