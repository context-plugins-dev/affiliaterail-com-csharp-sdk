using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderActivityPage
{
    [JsonPropertyName("data")]
    public required IReadOnlyList<FinderActivity> Data { get; init; }

    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Pass as <c>cursor</c> with the same filters to get older lines. Null on the last page.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
