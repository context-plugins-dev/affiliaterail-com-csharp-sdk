using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record PayoutBatchRun
{
    [JsonPropertyName("object")]
    public string Object { get; } = "payout_batch_run";

    [JsonPropertyName("batches")]
    public required IReadOnlyList<PayoutBatch> Batches { get; init; }

    [JsonPropertyName("created")]
    public required IReadOnlyList<Created> Created { get; init; }

    [JsonPropertyName("upgraded")]
    public required IReadOnlyList<string> Upgraded { get; init; }

    [JsonPropertyName("refreshed")]
    public required IReadOnlyList<string> Refreshed { get; init; }

    [JsonPropertyName("skipped")]
    public required IReadOnlyList<Skipped> Skipped { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
