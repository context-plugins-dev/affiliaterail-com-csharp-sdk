using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Rule
{
    /// <summary>
    /// Prefixed id (<c>flw_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?flw_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "rule";

    /// <summary>
    /// Prefixed id (<c>prg_…</c>)
    /// </summary>
    [JsonPropertyName("program_id")]
    [RegularExpression("^(sample_)?prg_")]
    public required string ProgramId { get; init; }

    /// <summary>
    /// Prefixed id (<c>grp_…</c>)
    /// </summary>
    [JsonPropertyName("group_id")]
    [RegularExpression("^(sample_)?grp_")]
    public required string? GroupId { get; init; }

    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [JsonPropertyName("partner_id")]
    [RegularExpression("^(sample_)?part_")]
    public required string? PartnerId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("description")]
    public required string? Description { get; init; }

    [JsonPropertyName("trigger")]
    public required Trigger Trigger { get; init; }

    [JsonPropertyName("action")]
    public required ActionEnum Action { get; init; }

    [JsonPropertyName("rate_type")]
    public required RateType RateType { get; init; }

    /// <summary>
    /// Basis points for percent, minor units for fixed. The fallback when no branch matches.
    /// </summary>
    [JsonPropertyName("rate_value")]
    public required int RateValue { get; init; }

    [JsonPropertyName("approval_mode")]
    public required ApprovalMode ApprovalMode { get; init; }

    [JsonPropertyName("approval_delay_days")]
    public required int? ApprovalDelayDays { get; init; }

    /// <summary>
    /// Lower runs first
    /// </summary>
    [JsonPropertyName("priority")]
    public required int Priority { get; init; }

    [JsonPropertyName("status")]
    public required StatusAffiliaterailComCommissionRulesApi Status { get; init; }

    /// <summary>
    /// Prefixed id (<c>grp_…</c>)
    /// </summary>
    [JsonPropertyName("switch_to_group_id")]
    [RegularExpression("^(sample_)?grp_")]
    public required string? SwitchToGroupId { get; init; }

    /// <summary>
    /// Your own key/value data, stored as given
    /// </summary>
    [JsonPropertyName("metadata")]
    public required IReadOnlyDictionary<string, object>? Metadata { get; init; }

    [JsonPropertyName("branches")]
    public required IReadOnlyList<RuleBranch> Branches { get; init; }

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
