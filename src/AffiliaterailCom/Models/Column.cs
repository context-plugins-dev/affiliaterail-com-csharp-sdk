using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Column
{
    [JsonPropertyName("stage")]
    public required Stage Stage { get; init; }

    /// <summary>
    /// Every card in the stage; <c>cards</c> holds up to 100
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    [JsonPropertyName("cards")]
    public required IReadOnlyList<FinderPipelineCard> Cards { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
