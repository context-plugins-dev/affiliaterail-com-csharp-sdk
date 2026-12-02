using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderErrorError
{
    [JsonPropertyName("error")]
    public required ErrorAffiliaterailComRecruitAffiliatesWebhooksApi Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
