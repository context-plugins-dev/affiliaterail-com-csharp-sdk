using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderSettings
{
    [JsonPropertyName("object")]
    public string Object { get; } = "finder_settings";

    [JsonPropertyName("plan")]
    public required string Plan { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("trial_ends_at")]
    public required DateTimeOffset? TrialEndsAt { get; init; }

    [JsonPropertyName("livemode")]
    public required bool Livemode { get; init; }

    [JsonPropertyName("seats")]
    public required Seats Seats { get; init; }

    [JsonPropertyName("inboxes")]
    public required IReadOnlyList<FinderInbox> Inboxes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
