using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record RiskFlag
{
    /// <summary>
    /// Prefixed id (<c>rsk_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?rsk_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "risk_flag";

    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    [JsonPropertyName("severity")]
    public required Severity Severity { get; init; }

    [JsonPropertyName("status")]
    public required Status1AffiliaterailComRiskApi Status { get; init; }

    /// <summary>
    /// What the check saw: rates, ids, windows
    /// </summary>
    [JsonPropertyName("evidence")]
    public required IReadOnlyDictionary<string, object> Evidence { get; init; }

    [JsonPropertyName("partner")]
    public required PartnerAffiliaterailComRiskApi? Partner { get; init; }

    [JsonPropertyName("customer")]
    public required CustomerAffiliaterailComRiskApi? Customer { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("resolved_at")]
    public required DateTimeOffset? ResolvedAt { get; init; }

    [JsonPropertyName("resolved_by")]
    public required string? ResolvedBy { get; init; }

    [JsonPropertyName("resolution_note")]
    public required string? ResolutionNote { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
