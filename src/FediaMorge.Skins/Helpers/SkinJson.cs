// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FediaMorge.Skins.Helpers;

/// <summary>Reads and writes skin.json files: camelCase, comments and trailing commas allowed for hand editing.</summary>
public static class SkinJson
{
    /// <summary>The file every skin folder must contain.</summary>
    public const string FileName = "skin.json";

    /// <summary>Serializer options for skins.</summary>
    public static JsonSerializerOptions Options { get; } = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>Parses a skin; throws <see cref="JsonException" /> or <see cref="InvalidDataException" /> when invalid.</summary>
    public static SkinDefinition Parse(string json)
    {
        return JsonSerializer.Deserialize<SkinDefinition>(json, Options) ??
               throw new InvalidDataException("The skin file is empty.");
    }

    /// <summary>Serializes a skin for saving as skin.json.</summary>
    public static string Write(SkinDefinition skin)
    {
        return JsonSerializer.Serialize(skin, Options);
    }
}
