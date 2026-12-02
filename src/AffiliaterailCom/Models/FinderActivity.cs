using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderActivity
{
    /// <summary>
    /// <c>fact_...</c>
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "finder_activity";

    /// <summary>
    /// What happened, like <c>stage.moved</c>, <c>note.added</c> or <c>reply.received</c>. The list is in the API guide.
    /// </summary>
    [JsonPropertyName("verb")]
    public required string Verb { get; init; }

    [JsonPropertyName("actor")]
    public required Actor Actor { get; init; }

    [JsonPropertyName("prospect_id")]
    public required string? ProspectId { get; init; }

    [JsonPropertyName("prospect_name")]
    public required string? ProspectName { get; init; }

    [JsonPropertyName("campaign_id")]
    public required string? CampaignId { get; init; }

    [JsonPropertyName("deal_id")]
    public required string? DealId { get; init; }

    /// <summary>
    /// Small context: a stage pair, a reply kind, a count. Only the keys the API guide lists.
    /// </summary>
    [JsonPropertyName("data")]
    public required IReadOnlyDictionary<string, object> Data { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
