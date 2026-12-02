using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderWebhookEndpointPage
{
    [JsonPropertyName("data")]
    public required IReadOnlyList<FinderWebhookEndpoint> Data { get; init; }

    /// <summary>
    /// True when <c>next_cursor</c> fetches more
    /// </summary>
    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Every object matching the filters, ignoring the cursor
    /// </summary>
    [JsonPropertyName("total_count")]
    public required int TotalCount { get; init; }

    /// <summary>
    /// Pass as <c>cursor</c> with the same filters to get the next page. Null on the last page.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
