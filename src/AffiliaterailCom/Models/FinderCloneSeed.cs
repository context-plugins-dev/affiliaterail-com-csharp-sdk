using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderCloneSeed
{
    [JsonPropertyName("kind")]
    public required Kind2 Kind { get; init; }

    /// <summary>
    /// The stable key: a host, a lower-case handle, a YouTube channel ref or a podcast id
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; init; }

    /// <summary>
    /// A link a person can open
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }

    /// <summary>
    /// What the app calls them
    /// </summary>
    [JsonPropertyName("label")]
    public required string Label { get; init; }

    /// <summary>
    /// Set when the creator came from <c>prospect_ids</c>, not a pasted link
    /// </summary>
    [JsonPropertyName("prospect_id")]
    public required string? ProspectId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
