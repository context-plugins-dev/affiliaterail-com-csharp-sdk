using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Models;

public record Condition2
{
    [JsonPropertyName("any")]
    public required IReadOnlyList<Condition4> Any { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
