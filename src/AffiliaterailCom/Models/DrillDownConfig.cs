using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

/// <summary>
/// How a row's <c>key</c> becomes a filter on the report and list endpoints
/// </summary>
public record DrillDownConfig
{
    [JsonPropertyName("field")]
    public required string Field { get; init; }

    [JsonPropertyName("filter_type")]
    public required string FilterType { get; init; }

    [JsonPropertyName("value_prop")]
    public required string ValueProp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
