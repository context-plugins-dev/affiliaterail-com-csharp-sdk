using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderPipelineCard
{
    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [JsonPropertyName("prospect_id")]
    [RegularExpression("^(sample_)?fdi_")]
    public required string ProspectId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("channel")]
    public required Channel Channel { get; init; }

    [JsonPropertyName("url")]
    public required string? Url { get; init; }

    [JsonPropertyName("stage")]
    public required Stage Stage { get; init; }

    [JsonPropertyName("assignee_user_id")]
    public required string? AssigneeUserId { get; init; }

    [JsonPropertyName("tags")]
    public required IReadOnlyList<string> Tags { get; init; }

    [JsonPropertyName("deal")]
    public required Deal? Deal { get; init; }

    [JsonPropertyName("campaign_id")]
    public required string? CampaignId { get; init; }

    /// <summary>
    /// The lane the card sits in inside its stage, from <c>GET /lanes</c>, or null for the stage's main column
    /// </summary>
    [JsonPropertyName("lane_id")]
    public required string? LaneId { get; init; }

    /// <summary>
    /// The follow-up date a teammate set, <c>YYYY-MM-DD</c>, or null. The card shows as due from the start of that day (UTC).
    /// </summary>
    [JsonPropertyName("follow_up_on")]
    public required string? FollowUpOn { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
