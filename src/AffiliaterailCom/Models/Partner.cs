using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Core.Validation;
using AffiliaterailCom.Core.Validation.Attributes;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Partner
{
    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?part_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "partner";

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

    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public required string Email { get; init; }

    [JsonPropertyName("first_name")]
    public required string? FirstName { get; init; }

    [JsonPropertyName("last_name")]
    public required string? LastName { get; init; }

    [JsonPropertyName("display_name")]
    public required string? DisplayName { get; init; }

    [JsonPropertyName("company_name")]
    public required string? CompanyName { get; init; }

    [JsonPropertyName("website_url")]
    public required string? WebsiteUrl { get; init; }

    [JsonPropertyName("country_code")]
    public required string? CountryCode { get; init; }

    [JsonPropertyName("language_code")]
    public required string? LanguageCode { get; init; }

    /// <summary>
    /// The <c>?ref=</c> value
    /// </summary>
    [JsonPropertyName("handle")]
    public required string Handle { get; init; }

    [JsonPropertyName("status")]
    public required Status1AffiliaterailComPartnersApi Status { get; init; }

    [JsonPropertyName("decline_reason")]
    public required string? DeclineReason { get; init; }

    [JsonPropertyName("suspension_reason")]
    public required string? SuspensionReason { get; init; }

    /// <summary>
    /// The program's currency; every amount on this partner is in it
    /// </summary>
    [JsonPropertyName("currency")]
    [StringLength(3, MinimumLength = 3)]
    public required string Currency { get; init; }

    /// <summary>
    /// Per-partner threshold override; null means the program's
    /// </summary>
    [JsonPropertyName("min_payout_minor")]
    public required int? MinPayoutMinor { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("terms_accepted_at")]
    public required DateTimeOffset? TermsAcceptedAt { get; init; }

    [JsonPropertyName("terms_version")]
    public required string? TermsVersion { get; init; }

    [JsonPropertyName("completed_onboarding")]
    public required bool CompletedOnboarding { get; init; }

    [JsonPropertyName("email_first_referral")]
    public required bool EmailFirstReferral { get; init; }

    [JsonPropertyName("email_new_referral")]
    public required bool EmailNewReferral { get; init; }

    [JsonPropertyName("email_payout_paid")]
    public required bool EmailPayoutPaid { get; init; }

    /// <summary>
    /// Your own key/value data, stored as given
    /// </summary>
    [JsonPropertyName("metadata")]
    public required IReadOnlyDictionary<string, object>? Metadata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stats")]
    public PartnerStats? Stats { get; init; }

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
