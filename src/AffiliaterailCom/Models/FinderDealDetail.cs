using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderDealDetail
{
    /// <summary>
    /// Prefixed id (<c>fdl_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fdl_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "finder_deal";

    /// <summary>
    /// Prefixed id (<c>fbr_…</c>)
    /// </summary>
    [JsonPropertyName("brand_id")]
    [RegularExpression("^(sample_)?fbr_")]
    public required string BrandId { get; init; }

    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [JsonPropertyName("prospect_id")]
    [RegularExpression("^(sample_)?fdi_")]
    public required string ProspectId { get; init; }

    [JsonPropertyName("prospect_name")]
    public required string ProspectName { get; init; }

    /// <summary>
    /// <c>saved</c> terms can change. <c>agreed</c> and <c>activated</c> are frozen.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAffiliaterailComRecruitAffiliatesAiApi Status { get; init; }

    /// <summary>
    /// Goes up by one each time new terms are offered
    /// </summary>
    [JsonPropertyName("version")]
    public required int Version { get; init; }

    [JsonPropertyName("terms")]
    public required FinderDealTerms? Terms { get; init; }

    [JsonPropertyName("terms_summary")]
    public required string? TermsSummary { get; init; }

    [JsonPropertyName("verdict")]
    public required Verdict? Verdict { get; init; }

    [JsonPropertyName("their_ask")]
    public required string? TheirAsk { get; init; }

    [JsonPropertyName("notes")]
    public required string? Notes { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("agreed_at")]
    public required DateTimeOffset? AgreedAt { get; init; }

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

    /// <summary>
    /// Every version of the terms, oldest first
    /// </summary>
    [JsonPropertyName("versions")]
    public required IReadOnlyList<FinderDealVersion> Versions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
