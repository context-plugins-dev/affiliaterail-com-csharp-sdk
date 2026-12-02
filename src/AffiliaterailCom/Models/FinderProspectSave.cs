using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderProspectSave
{
    /// <summary>
    /// 1 to 100 prospect ids
    /// </summary>
    [JsonPropertyName("ids")]
    [MinLength(1)]
    [MaxLength(100)]
    public required IReadOnlyList<string> Ids { get; init; }

    /// <summary>
    /// Also put them on this list
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("list_id")]
    [RegularExpression("^(sample_)?fls_")]
    public string? ListId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
