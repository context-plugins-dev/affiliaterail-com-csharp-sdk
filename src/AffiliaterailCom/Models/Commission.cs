using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Commission
{
    /// <summary>
    /// Prefixed id (<c>com_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?com_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "commission";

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
    /// Prefixed id (<c>sale_…</c>)
    /// </summary>
    [JsonPropertyName("sale_id")]
    [RegularExpression("^(sample_)?sale_")]
    public required string? SaleId { get; init; }

    /// <summary>
    /// Prefixed id (<c>cus_…</c>)
    /// </summary>
    [JsonPropertyName("customer_id")]
    [RegularExpression("^(sample_)?cus_")]
    public required string? CustomerId { get; init; }

    /// <summary>
    /// Which commission rule produced it
    /// </summary>
    [JsonPropertyName("rule_id")]
    [RegularExpression("^(sample_)?flw_")]
    public required string? RuleId { get; init; }

    /// <summary>
    /// And which branch
    /// </summary>
    [JsonPropertyName("rule_branch_id")]
    [RegularExpression("^(sample_)?flb_")]
    public required string? RuleBranchId { get; init; }

    [JsonPropertyName("kind")]
    public required Kind Kind { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("amount_minor")]
    public required int AmountMinor { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("revenue_minor")]
    public required int? RevenueMinor { get; init; }

    /// <summary>
    /// ISO-4217
    /// </summary>
    [JsonPropertyName("currency")]
    [StringLength(3, MinimumLength = 3)]
    public required string Currency { get; init; }

    [JsonPropertyName("status")]
    public required StatusAffiliaterailComCommissionsApi Status { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("mature_at")]
    public required DateTimeOffset? MatureAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("approved_at")]
    public required DateTimeOffset? ApprovedAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("voided_at")]
    public required DateTimeOffset? VoidedAt { get; init; }

    [JsonPropertyName("void_reason")]
    public required string? VoidReason { get; init; }

    /// <summary>
    /// Prefixed id (<c>pyt_…</c>)
    /// </summary>
    [JsonPropertyName("payout_id")]
    [RegularExpression("^(sample_)?pyt_")]
    public required string? PayoutId { get; init; }

    /// <summary>
    /// Your own key/value data, stored as given
    /// </summary>
    [JsonPropertyName("metadata")]
    public required IReadOnlyDictionary<string, object>? Metadata { get; init; }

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
