using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Models;

public record Condition3
{
    /// <summary>
    /// A comparison <c>{ field, op, value }</c> or a group <c>{ all: [...] }</c>, <c>{ any: [...] }</c>, <c>{ not: ... }</c>. Numeric ranges are inclusive.
    /// </summary>
    [JsonPropertyName("not")]
    public required Condition4 Not { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
