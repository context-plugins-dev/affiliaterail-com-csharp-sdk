using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderAsk
{
    [JsonPropertyName("object")]
    public string Object { get; } = "finder_ask";

    /// <summary>
    /// The filters the question set. Only what the question said or plainly meant
    /// </summary>
    [JsonPropertyName("understood")]
    public required Understood Understood { get; init; }

    /// <summary>
    /// Parts of the question no filter can hold, in your words
    /// </summary>
    [JsonPropertyName("not_understood")]
    public required IReadOnlyList<string> NotUnderstood { get; init; }

    /// <summary>
    /// How many of this brand's prospects match
    /// </summary>
    [JsonPropertyName("matched")]
    public required int Matched { get; init; }

    /// <summary>
    /// The first matches, best fit first
    /// </summary>
    [JsonPropertyName("prospects")]
    public required IReadOnlyList<FinderProspect> Prospects { get; init; }

    /// <summary>
    /// Set when under 10 match and the question had a topic: pass it to <c>POST /searches</c> to look for more. Asking never starts a search
    /// </summary>
    [JsonPropertyName("search_for_the_gap")]
    public required SearchForTheGap? SearchForTheGap { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
