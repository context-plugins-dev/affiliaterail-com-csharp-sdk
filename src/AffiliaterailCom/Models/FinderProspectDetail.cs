using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderProspectDetail
{
    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fdi_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "finder_prospect";

    /// <summary>
    /// Prefixed id (<c>fbr_…</c>)
    /// </summary>
    [JsonPropertyName("brand_id")]
    [RegularExpression("^(sample_)?fbr_")]
    public required string BrandId { get; init; }

    [JsonPropertyName("channel")]
    public required Channel Channel { get; init; }

    [JsonPropertyName("source")]
    public required string Source { get; init; }

    /// <summary>
    /// The domain, or the YouTube channel id
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("url")]
    public required string? Url { get; init; }

    [JsonPropertyName("country")]
    public required string? Country { get; init; }

    [JsonPropertyName("language")]
    public required string? Language { get; init; }

    /// <summary>
    /// 0 to 100. Null on YouTube rows until the YouTube score is switched on.
    /// </summary>
    [JsonPropertyName("score")]
    public required int? Score { get; init; }

    [JsonPropertyName("fit")]
    public required Fit? Fit { get; init; }

    [JsonPropertyName("fit_label")]
    public required string? FitLabel { get; init; }

    [JsonPropertyName("metrics")]
    public required IReadOnlyList<FinderMetric> Metrics { get; init; }

    [JsonPropertyName("evidence")]
    public required IReadOnlyList<FinderEvidence> Evidence { get; init; }

    [JsonPropertyName("is_new")]
    public required bool IsNew { get; init; }

    [JsonPropertyName("saved")]
    public required bool Saved { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("saved_at")]
    public required DateTimeOffset? SavedAt { get; init; }

    [JsonPropertyName("hidden")]
    public required bool Hidden { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("hidden_at")]
    public required DateTimeOffset? HiddenAt { get; init; }

    [JsonPropertyName("hide_reason")]
    public required HideReason? HideReason { get; init; }

    [JsonPropertyName("stage")]
    public required Stage? Stage { get; init; }

    [JsonPropertyName("assignee_user_id")]
    public required string? AssigneeUserId { get; init; }

    [JsonPropertyName("list_ids")]
    public required IReadOnlyList<string> ListIds { get; init; }

    [JsonPropertyName("tags")]
    public required IReadOnlyList<string> Tags { get; init; }

    [JsonPropertyName("note")]
    public required string? Note { get; init; }

    /// <summary>
    /// Revealed address. Always null on a row marked do not contact.
    /// </summary>
    [JsonPropertyName("email")]
    public required string? Email { get; init; }

    [JsonPropertyName("email_verification")]
    public required string? EmailVerification { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("email_revealed_at")]
    public required DateTimeOffset? EmailRevealedAt { get; init; }

    [JsonPropertyName("do_not_contact")]
    public required DoNotContact? DoNotContact { get; init; }

    [JsonPropertyName("deal")]
    public required Deal? Deal { get; init; }

    /// <summary>
    /// The follow-up date a teammate set, <c>YYYY-MM-DD</c>, or null. The card shows as due from the start of that day (UTC).
    /// </summary>
    [JsonPropertyName("follow_up_on")]
    public required string? FollowUpOn { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("last_seen_at")]
    public required DateTimeOffset? LastSeenAt { get; init; }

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
    /// The lists this prospect is on
    /// </summary>
    [JsonPropertyName("lists")]
    public required IReadOnlyList<ListModel> Lists { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
