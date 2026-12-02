using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderWebhookEndpointCreate
{
    /// <summary>
    /// A public https:// address
    /// </summary>
    [JsonPropertyName("url")]
    [StringLength(2048, MinimumLength = 1)]
    public required string Url { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kind")]
    public Kind1? Kind { get; init; } = Kind1.Webhook;

    /// <summary>
    /// Event names from the catalogue on the webhooks docs page. Leave empty for every event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_types")]
    [MaxLength(100)]
    public IReadOnlyList<string>? EventTypes { get; init; }

    /// <summary>
    /// false makes a test endpoint
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("livemode")]
    public bool? Livemode { get; init; } = true;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
