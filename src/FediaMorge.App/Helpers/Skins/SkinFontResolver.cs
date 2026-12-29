// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Microsoft.UI.Xaml.Media;

namespace FediaMorge.App.Helpers.Skins;

/// <summary>
///     Turns a skin font into a <see cref="FontFamily" />: an installed family ("Bahnschrift"), or a font file shipped in
///     the skin folder written as "fonts/Orbitron.ttf#Orbitron".
/// </summary>
public static class SkinFontResolver
{
    private const char FamilySeparator = '#';
    private static readonly string[] FontFileExtensions = [".ttf", ".otf"];

    /// <summary>The font, or null when <paramref name="font" /> is empty or names a missing file.</summary>
    public static FontFamily? Resolve(string? font, string? skinDirectory)
    {
        if (string.IsNullOrWhiteSpace(font)) return null;

        var separatorIndex = font.LastIndexOf(FamilySeparator);
        var filePart = separatorIndex > 0 ? font[..separatorIndex] : font;
        var isFile =
            FontFileExtensions.Any(extension => filePart.EndsWith(extension, StringComparison.OrdinalIgnoreCase));
        if (!isFile) return new FontFamily(font.Trim());
        if (skinDirectory is null || separatorIndex <= 0) return null;

        var path = Path.GetFullPath(Path.Combine(skinDirectory, filePart));
        if (!path.StartsWith(Path.GetFullPath(skinDirectory), StringComparison.OrdinalIgnoreCase) ||
            !File.Exists(path)) return null;
        return new FontFamily(new Uri(path).AbsoluteUri + font[separatorIndex..]);
    }
}
