using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Models;

public record Condition1
{
    [JsonPropertyName("all")]
    public required IReadOnlyList<Condition4> All { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
