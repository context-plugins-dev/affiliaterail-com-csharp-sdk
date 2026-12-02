using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderProspectHide
{
    /// <summary>
    /// 1 to 100 prospect ids
    /// </summary>
    [JsonPropertyName("ids")]
    [MinLength(1)]
    [MaxLength(100)]
    public required IReadOnlyList<string> Ids { get; init; }

    /// <summary>
    /// Why they're not a fit. Some reasons also tune the brand's settings; <c>effects</c> in the answer says which.
    /// </summary>
    [JsonPropertyName("reason")]
    public required Reason Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
