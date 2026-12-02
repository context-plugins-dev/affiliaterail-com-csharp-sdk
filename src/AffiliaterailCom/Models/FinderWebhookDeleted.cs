using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderWebhookDeleted
{
    /// <summary>
    /// Prefixed id (<c>fwe_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fwe_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "finder_webhook_endpoint";

    [JsonPropertyName("deleted")]
    public string Deleted { get; } = "True";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
