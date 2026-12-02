using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderCloneProfile
{
    [JsonPropertyName("object")]
    public string Object { get; } = "finder_clone_profile";

    /// <summary>
    /// The creators read, at most ten
    /// </summary>
    [JsonPropertyName("seeds")]
    public required IReadOnlyList<FinderCloneSeed> Seeds { get; init; }

    /// <summary>
    /// Lines that aren't a creator we can read, and why
    /// </summary>
    [JsonPropertyName("rejected")]
    public required IReadOnlyList<Rejected> Rejected { get; init; }

    /// <summary>
    /// Advice on the number of creators: three to seven works best
    /// </summary>
    [JsonPropertyName("warning")]
    public required string? Warning { get; init; }

    /// <summary>
    /// Labels of creators we couldn't read. The profile is written from the rest.
    /// </summary>
    [JsonPropertyName("unread")]
    public required IReadOnlyList<string> Unread { get; init; }

    /// <summary>
    /// False when the profile has no topic, brand or hashtag, so a search would find nothing. Edit it before you start one.
    /// </summary>
    [JsonPropertyName("searchable")]
    public required bool Searchable { get; init; }

    [JsonPropertyName("profile")]
    public required FinderCloneProfileBody Profile { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
