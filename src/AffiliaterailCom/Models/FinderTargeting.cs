using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderTargeting
{
    [JsonPropertyName("size_preference")]
    public required SizePreference SizePreference { get; init; }

    /// <summary>
    /// ISO 3166-1 alpha-2, upper case
    /// </summary>
    [JsonPropertyName("target_countries")]
    public required IReadOnlyList<string> TargetCountries { get; init; }

    /// <summary>
    /// <c>boost</c> ranks target countries higher; <c>hide</c> leaves known other countries out of Discover
    /// </summary>
    [JsonPropertyName("strictness")]
    public required Strictness Strictness { get; init; }

    /// <summary>
    /// ISO 639-1
    /// </summary>
    [JsonPropertyName("languages")]
    public required IReadOnlyList<string> Languages { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
