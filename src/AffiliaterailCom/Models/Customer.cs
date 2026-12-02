using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Customer
{
    /// <summary>
    /// Prefixed id (<c>cus_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?cus_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "customer";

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
    /// Prefixed id (<c>ref_…</c>)
    /// </summary>
    [JsonPropertyName("referral_id")]
    [RegularExpression("^(sample_)?ref_")]
    public required string? ReferralId { get; init; }

    /// <summary>
    /// Prefixed id (<c>lnk_…</c>)
    /// </summary>
    [JsonPropertyName("link_id")]
    [RegularExpression("^(sample_)?lnk_")]
    public required string? LinkId { get; init; }

    /// <summary>
    /// Prefixed id (<c>cpn_…</c>)
    /// </summary>
    [JsonPropertyName("coupon_id")]
    [RegularExpression("^(sample_)?cpn_")]
    public required string? CouponId { get; init; }

    [JsonPropertyName("processor")]
    public required Processor? Processor { get; init; }

    [JsonPropertyName("external_customer_id")]
    public required string? ExternalCustomerId { get; init; }

    [JsonPropertyName("external_subscription_id")]
    public required string? ExternalSubscriptionId { get; init; }

    [JsonPropertyName("email")]
    public required string? Email { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("identifier")]
    public required string? Identifier { get; init; }

    [JsonPropertyName("status")]
    public required Status1 Status { get; init; }

    [JsonPropertyName("tracked_by")]
    public required TrackedBy TrackedBy { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("lead_at")]
    public required DateTimeOffset? LeadAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("converted_at")]
    public required DateTimeOffset? ConvertedAt { get; init; }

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
