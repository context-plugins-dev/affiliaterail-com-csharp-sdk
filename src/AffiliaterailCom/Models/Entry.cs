using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Entry
{
    [JsonPropertyName("kind")]
    public required KindAffiliaterailComRecruitAffiliatesAiApi Kind { get; init; }

    [JsonPropertyName("value")]
    [StringLength(320, MinimumLength = 1)]
    public required string Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
