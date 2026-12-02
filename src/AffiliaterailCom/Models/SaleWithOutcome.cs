using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record SaleWithOutcome
{
    /// <summary>
    /// Prefixed id (<c>sale_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?sale_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "sale";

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
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [JsonPropertyName("partner_id")]
    [RegularExpression("^(sample_)?part_")]
    public required string PartnerId { get; init; }

    [JsonPropertyName("external_charge_id")]
    public required string ExternalChargeId { get; init; }

    [JsonPropertyName("external_payment_intent_id")]
    public required string? ExternalPaymentIntentId { get; init; }

    [JsonPropertyName("processor")]
    public required Processor Processor { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("amount_minor")]
    public required int AmountMinor { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("tax_minor")]
    public required int? TaxMinor { get; init; }

    /// <summary>
    /// ISO-4217
    /// </summary>
    [JsonPropertyName("currency")]
    [StringLength(3, MinimumLength = 3)]
    public required string Currency { get; init; }

    [JsonPropertyName("billing_type")]
    public required BillingType BillingType { get; init; }

    [JsonPropertyName("interval")]
    public required Interval? Interval { get; init; }

    [JsonPropertyName("product_id")]
    public required string? ProductId { get; init; }

    [JsonPropertyName("product_name")]
    public required string? ProductName { get; init; }

    [JsonPropertyName("is_first_sale")]
    public required bool IsFirstSale { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("occurred_at")]
    public required DateTimeOffset OccurredAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("refunded_at")]
    public required DateTimeOffset? RefundedAt { get; init; }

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

    /// <summary>
    /// <c>commission_created</c> when the sale produced a commission; <c>sale_recorded</c> when we accepted the sale and paid nobody (see <c>warnings</c> for why)
    /// </summary>
    [JsonPropertyName("activity_outcome")]
    public required ActivityOutcome ActivityOutcome { get; init; }

    /// <summary>
    /// Partial-success notes; empty when a commission was created
    /// </summary>
    [JsonPropertyName("warnings")]
    public required IReadOnlyList<WriteWarning> Warnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
