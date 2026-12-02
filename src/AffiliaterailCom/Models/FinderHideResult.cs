using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderHideResult
{
    [JsonPropertyName("object")]
    public string Object { get; } = "finder_hide_result";

    [JsonPropertyName("hidden")]
    public required IReadOnlyList<string> Hidden { get; init; }

    /// <summary>
    /// What the reason changed in the brand's settings, if anything
    /// </summary>
    [JsonPropertyName("effects")]
    public required IReadOnlyList<object> Effects { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
