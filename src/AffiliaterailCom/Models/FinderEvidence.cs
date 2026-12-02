using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderEvidence
{
    [JsonPropertyName("url")]
    public required string? Url { get; init; }

    [JsonPropertyName("title")]
    public required string? Title { get; init; }

    [JsonPropertyName("content_type")]
    public required string? ContentType { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("published_at")]
    public required DateTimeOffset? PublishedAt { get; init; }

    [JsonPropertyName("competitors_named")]
    public required IReadOnlyList<string> CompetitorsNamed { get; init; }

    [JsonPropertyName("promotes_at")]
    public required string? PromotesAt { get; init; }

    [JsonPropertyName("rank_or_views")]
    public required double? RankOrViews { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
