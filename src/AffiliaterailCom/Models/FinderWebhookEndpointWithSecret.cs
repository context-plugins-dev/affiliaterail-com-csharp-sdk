using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderWebhookEndpointWithSecret
{
    /// <summary>
    /// Prefixed id (<c>fwe_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fwe_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "finder_webhook_endpoint";

    [JsonPropertyName("url")]
    public required string Url { get; init; }

    /// <summary>
    /// <c>slack</c> sends a Slack message to a Slack incoming webhook address instead of signed JSON
    /// </summary>
    [JsonPropertyName("kind")]
    public required KindAffiliaterailComRecruitAffiliatesWebhooksApi Kind { get; init; }

    /// <summary>
    /// The events this endpoint gets. Empty means every event.
    /// </summary>
    [JsonPropertyName("event_types")]
    public required IReadOnlyList<string> EventTypes { get; init; }

    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// false for a test endpoint, which only gets test events
    /// </summary>
    [JsonPropertyName("livemode")]
    public required bool Livemode { get; init; }

    /// <summary>
    /// After a rotation, when the old secret stops signing. Null when only one secret is live.
    /// </summary>
    [JsonPropertyName("previous_secret_expires_at")]
    public required DateTimeOffset? PreviousSecretExpiresAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The signing secret. Shown here once, and never again. Keep it somewhere safe.
    /// </summary>
    [JsonPropertyName("secret")]
    public required string Secret { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
