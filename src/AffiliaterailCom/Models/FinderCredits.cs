using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderCredits
{
    [JsonPropertyName("object")]
    public string Object { get; } = "finder_credits";

    [JsonPropertyName("balances")]
    public required IReadOnlyList<FinderCreditBalance> Balances { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
