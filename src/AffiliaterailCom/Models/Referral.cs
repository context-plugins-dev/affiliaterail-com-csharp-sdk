using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Referral
{
    /// <summary>
    /// Prefixed id (<c>ref_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?ref_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "referral";

    /// <summary>
    /// Prefixed id (<c>prg_…</c>)
    /// </summary>
    [JsonPropertyName("program_id")]
    [RegularExpression("^(sample_)?prg_")]
    public required string ProgramId { get; init; }

    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [JsonPropertyName("partner_id")]
    [RegularExpression("^(sample_)?part_")]
    public required string PartnerId { get; init; }

    /// <summary>
    /// Prefixed id (<c>lnk_…</c>)
    /// </summary>
    [JsonPropertyName("link_id")]
    [RegularExpression("^(sample_)?lnk_")]
    public required string? LinkId { get; init; }

    [JsonPropertyName("landing_url")]
    public required string? LandingUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utm")]
    public object? Utm { get; init; }

    [JsonPropertyName("tracked_by")]
    public required TrackedBy TrackedBy { get; init; }

    [JsonPropertyName("status")]
    public required StatusAffiliaterailComReferralsApi Status { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required DateTimeOffset ExpiresAt { get; init; }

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
