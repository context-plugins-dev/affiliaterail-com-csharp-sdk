using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderSaveResult
{
    [JsonPropertyName("object")]
    public string Object { get; } = "finder_save_result";

    /// <summary>
    /// The ids that weren't saved before this call
    /// </summary>
    [JsonPropertyName("saved")]
    public required IReadOnlyList<string> Saved { get; init; }

    /// <summary>
    /// True when the brand has no default offer yet, so these have no deal until one is written
    /// </summary>
    [JsonPropertyName("needs_offer")]
    public required bool NeedsOffer { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
