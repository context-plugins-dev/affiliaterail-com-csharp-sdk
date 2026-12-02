using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record MaturingCommissionList
{
    [JsonPropertyName("data")]
    public required IReadOnlyList<Commission> Data { get; init; }

    /// <summary>
    /// Pass the last object's id as <c>starting_after</c> to fetch the next page
    /// </summary>
    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Count of every object matching the filters, ignoring the cursor
    /// </summary>
    [JsonPropertyName("total_count")]
    public required int TotalCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
