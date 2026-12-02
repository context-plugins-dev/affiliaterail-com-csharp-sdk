using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

/// <summary>
/// The window of the same length immediately before <c>from</c>, in the same response, so no chart needs a second round trip. Null when <c>compare=none</c>.
/// </summary>
public record ReportPeriod
{
    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("from")]
    public required DateTimeOffset From { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("to")]
    public required DateTimeOffset To { get; init; }

    [JsonPropertyName("rows")]
    public required IReadOnlyList<ReportRow> Rows { get; init; }

    [JsonPropertyName("totals")]
    public required ReportRow Totals { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
