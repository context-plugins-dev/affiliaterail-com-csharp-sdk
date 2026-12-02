using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderRestoreResult
{
    [JsonPropertyName("object")]
    public string Object { get; } = "finder_restore_result";

    [JsonPropertyName("restored")]
    public required IReadOnlyList<string> Restored { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
