using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Report
{
    [JsonPropertyName("object")]
    public string Object { get; } = "report";

    [JsonPropertyName("dimension")]
    public required Dimension Dimension { get; init; }

    /// <summary>
    /// ISO-4217
    /// </summary>
    [JsonPropertyName("currency")]
    [StringLength(3, MinimumLength = 3)]
    public required string Currency { get; init; }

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

    /// <summary>
    /// The window of the same length immediately before <c>from</c>, in the same response, so no chart needs a second round trip. Null when <c>compare=none</c>.
    /// </summary>
    [JsonPropertyName("previous_period")]
    public required ReportPeriod? PreviousPeriod { get; init; }

    /// <summary>
    /// Totals against the previous period, basis points and all integers. Null when <c>compare=none</c>.
    /// </summary>
    [JsonPropertyName("delta")]
    public required ReportDelta? Delta { get; init; }

    /// <summary>
    /// How a row's <c>key</c> becomes a filter on the report and list endpoints
    /// </summary>
    [JsonPropertyName("drill_down_config")]
    public required DrillDownConfig DrillDownConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
