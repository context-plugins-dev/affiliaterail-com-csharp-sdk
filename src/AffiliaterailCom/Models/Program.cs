using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Program
{
    /// <summary>
    /// Prefixed id (<c>prg_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?prg_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "program";

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("product_name")]
    public required string ProductName { get; init; }

    [JsonPropertyName("website_url")]
    public required string WebsiteUrl { get; init; }

    /// <summary>
    /// ISO-4217
    /// </summary>
    [JsonPropertyName("currency")]
    [StringLength(3, MinimumLength = 3)]
    public required string Currency { get; init; }

    [JsonPropertyName("status")]
    public required StatusAffiliaterailComProgramsApi Status { get; init; }

    [JsonPropertyName("subdomain")]
    public required string Subdomain { get; init; }

    [JsonPropertyName("custom_domain")]
    public required string? CustomDomain { get; init; }

    [JsonPropertyName("terms_url")]
    public required string? TermsUrl { get; init; }

    [JsonPropertyName("terms_version")]
    public required string? TermsVersion { get; init; }

    [JsonPropertyName("cookie_days")]
    public required int CookieDays { get; init; }

    [JsonPropertyName("url_params")]
    public required IReadOnlyList<string> UrlParams { get; init; }

    [JsonPropertyName("commission_on_net_revenue")]
    public required bool CommissionOnNetRevenue { get; init; }

    [JsonPropertyName("holding_period_days")]
    public required int HoldingPeriodDays { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("min_payout_minor")]
    public required int MinPayoutMinor { get; init; }

    [JsonPropertyName("payout_term")]
    public required PayoutTerm PayoutTerm { get; init; }

    [JsonPropertyName("payout_methods")]
    public required IReadOnlyList<PayoutMethod> PayoutMethods { get; init; }

    [JsonPropertyName("block_self_referrals")]
    public required bool BlockSelfReferrals { get; init; }

    [JsonPropertyName("blocked_countries")]
    public required IReadOnlyList<string> BlockedCountries { get; init; }

    [JsonPropertyName("require_tax_forms")]
    public required bool RequireTaxForms { get; init; }

    [JsonPropertyName("auto_payouts_enabled")]
    public required bool AutoPayoutsEnabled { get; init; }

    [JsonPropertyName("processor")]
    public required Processor? Processor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stats")]
    public ProgramStats? Stats { get; init; }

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
