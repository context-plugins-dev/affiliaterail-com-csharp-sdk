using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Resource
{
    /// <summary>
    /// Prefixed id (<c>res_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?res_")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public string Object { get; } = "resource";

    /// <summary>
    /// Prefixed id (<c>prg_…</c>)
    /// </summary>
    [JsonPropertyName("program_id")]
    [RegularExpression("^(sample_)?prg_")]
    public required string ProgramId { get; init; }

    [JsonPropertyName("kind")]
    public required KindAffiliaterailComResourcesApi Kind { get; init; }

    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("url")]
    public required string Url { get; init; }

    [JsonPropertyName("folder")]
    public required string? Folder { get; init; }

    [JsonPropertyName("mime_type")]
    public required string? MimeType { get; init; }

    [JsonPropertyName("size_bytes")]
    public required int? SizeBytes { get; init; }

    /// <summary>
    /// Empty means every group sees it
    /// </summary>
    [JsonPropertyName("group_ids")]
    public required IReadOnlyList<string> GroupIds { get; init; }

    [JsonPropertyName("tag_ids")]
    public required IReadOnlyList<string> TagIds { get; init; }

    [JsonPropertyName("position")]
    public required int Position { get; init; }

    [JsonPropertyName("published")]
    public required bool Published { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("published_at")]
    public required DateTimeOffset? PublishedAt { get; init; }

    /// <summary>
    /// Your own key/value data, stored as given
    /// </summary>
    [JsonPropertyName("metadata")]
    public required IReadOnlyDictionary<string, object>? Metadata { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
