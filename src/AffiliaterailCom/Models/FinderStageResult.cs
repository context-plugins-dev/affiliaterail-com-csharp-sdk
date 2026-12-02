using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderStageResult
{
    [JsonPropertyName("object")]
    public string Object { get; } = "finder_stage_change";

    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [JsonPropertyName("prospect_id")]
    [RegularExpression("^(sample_)?fdi_")]
    public required string ProspectId { get; init; }

    [JsonPropertyName("previous")]
    public required Previous Previous { get; init; }

    [JsonPropertyName("stage")]
    public required Stage Stage { get; init; }

    [JsonPropertyName("changed")]
    public required bool Changed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
