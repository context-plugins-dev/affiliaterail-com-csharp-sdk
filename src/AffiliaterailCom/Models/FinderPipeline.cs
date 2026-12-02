using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderPipeline
{
    [JsonPropertyName("object")]
    public string Object { get; } = "finder_pipeline";

    /// <summary>
    /// Prefixed id (<c>fbr_…</c>)
    /// </summary>
    [JsonPropertyName("brand_id")]
    [RegularExpression("^(sample_)?fbr_")]
    public required string BrandId { get; init; }

    [JsonPropertyName("columns")]
    public required IReadOnlyList<Column> Columns { get; init; }

    [JsonPropertyName("metrics")]
    public required IReadOnlyList<FinderPipelineMetric> Metrics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
