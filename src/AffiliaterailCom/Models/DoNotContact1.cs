using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

/// <summary>
/// Marks this person do not contact across the organization. Lifting the mark is done in the app.
/// </summary>
public record DoNotContact1
{
    [JsonPropertyName("reason")]
    public required Reason1 Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
