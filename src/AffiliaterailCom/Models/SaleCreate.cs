using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Core.Validation.Attributes;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record SaleCreate
{
    /// <summary>
    /// Prefixed id (<c>prg_…</c>)
    /// </summary>
    [JsonPropertyName("program_id")]
    [RegularExpression("^(sample_)?prg_")]
    public required string ProgramId { get; init; }

    /// <summary>
    /// Prefixed id (<c>cus_…</c>)
    /// </summary>
    [JsonPropertyName("customer_id")]
    [RegularExpression("^(sample_)?cus_")]
    public required string CustomerId { get; init; }

    /// <summary>
    /// Your charge id. One charge produces at most one sale, forever.
    /// </summary>
    [JsonPropertyName("external_charge_id")]
    [MinLength(1)]
    public required string ExternalChargeId { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("amount_minor")]
    [Minimum(0)]
    public required int AmountMinor { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tax_minor")]
    [Minimum(0)]
    public int? TaxMinor { get; init; }

    /// <summary>
    /// ISO-4217
    /// </summary>
    [JsonPropertyName("currency")]
    [StringLength(3, MinimumLength = 3)]
    public required string Currency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billing_type")]
    public BillingType? BillingType { get; init; } = BillingType.Subscription;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interval")]
    public Interval? Interval { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("product_id")]
    public string? ProductId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("product_name")]
    public string? ProductName { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("occurred_at")]
    public DateTimeOffset? OccurredAt { get; init; }

    /// <summary>
    /// Your own key/value data, stored as given
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, object>? Metadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
