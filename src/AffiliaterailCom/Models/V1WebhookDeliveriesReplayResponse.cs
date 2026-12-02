using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record V1WebhookDeliveriesReplayResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "webhook_replay";

    /// <summary>
    /// The new pending delivery
    /// </summary>
    [JsonPropertyName("delivery_id")]
    public required string DeliveryId { get; init; }

    [JsonPropertyName("replay_of")]
    public required string ReplayOf { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
