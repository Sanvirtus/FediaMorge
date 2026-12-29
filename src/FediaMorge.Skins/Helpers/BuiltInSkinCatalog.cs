// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Skins.Helpers;

/// <summary>The skins that ship inside Fedia Morge (embedded skin.json resources).</summary>
internal static class BuiltInSkinCatalog
{
    /// <summary>The skin used when nothing else is chosen or a chosen skin was deleted.</summary>
    public const string DefaultId = "classic";

    private const string ResourcePrefix = "FediaMorge.Skins.";

    private static readonly string[] DisplayOrder =
    [
        DefaultId, "neon", "sakura", "forest", "cosmos", "aurora", "gothic", "retrowave", "cyberpunk", "matrix",
        "inferno",
        "ocean", "winter", "fireflies", "autumn", "storm", "halloween", "royal", "steampunk", "coffee", "candy",
        "desert", "zen"
    ];

    private static readonly Lazy<IReadOnlyList<SkinDefinition>> Skins = new(Load);

    /// <summary>The built-in skins in gallery order.</summary>
    public static IReadOnlyList<SkinDefinition> All => Skins.Value;

    /// <summary>True when <paramref name="id" /> belongs to a built-in skin.</summary>
    public static bool Contains(string id)
    {
        return All.Any(skin => string.Equals(skin.Id, id, StringComparison.OrdinalIgnoreCase));
    }

    private static IReadOnlyList<SkinDefinition> Load()
    {
        var assembly = typeof(BuiltInSkinCatalog).Assembly;
        var skins = new List<SkinDefinition>();
        foreach (var id in DisplayOrder)
        {
            using var stream = assembly.GetManifestResourceStream(ResourcePrefix + id + ".json")
                               ?? throw new InvalidOperationException(
                                   $"The built-in skin \"{id}\" is missing from the build.");
            using var reader = new StreamReader(stream);
            skins.Add(SkinValidator.Normalize(SkinJson.Parse(reader.ReadToEnd())) with { IsBuiltIn = true });
        }

        return skins;
    }
}
