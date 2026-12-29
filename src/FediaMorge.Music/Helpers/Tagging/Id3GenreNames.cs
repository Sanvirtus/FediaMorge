// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;

namespace FediaMorge.Music.Helpers.Tagging;

/// <summary>The numbered genres of ID3v1 (also referenced as "(17)" inside ID3v2 genre frames).</summary>
internal static class Id3GenreNames
{
    private static readonly string[] Names =
    [
        "Blues", "Classic Rock", "Country", "Dance", "Disco", "Funk", "Grunge", "Hip-Hop", "Jazz", "Metal",
        "New Age", "Oldies", "Other", "Pop", "R&B", "Rap", "Reggae", "Rock", "Techno", "Industrial",
        "Alternative", "Ska", "Death Metal", "Pranks", "Soundtrack", "Euro-Techno", "Ambient", "Trip-Hop", "Vocal",
        "Jazz+Funk",
        "Fusion", "Trance", "Classical", "Instrumental", "Acid", "House", "Game", "Sound Clip", "Gospel", "Noise",
        "AlternRock", "Bass", "Soul", "Punk", "Space", "Meditative", "Instrumental Pop", "Instrumental Rock", "Ethnic",
        "Gothic",
        "Darkwave", "Techno-Industrial", "Electronic", "Pop-Folk", "Eurodance", "Dream", "Southern Rock", "Comedy",
        "Cult", "Gangsta",
        "Top 40", "Christian Rap", "Pop/Funk", "Jungle", "Native American", "Cabaret", "New Wave", "Psychadelic",
        "Rave", "Showtunes",
        "Trailer", "Lo-Fi", "Tribal", "Acid Punk", "Acid Jazz", "Polka", "Retro", "Musical", "Rock & Roll", "Hard Rock"
    ];

    /// <summary>The name of genre <paramref name="number" />, or null when it is not a standard genre.</summary>
    public static string? Find(int number)
    {
        return number >= 0 && number < Names.Length ? Names[number] : null;
    }

    /// <summary>
    ///     Normalizes an ID3v2 genre value: "(17)" or "17" becomes "Rock", "(17)Hard Rock" keeps the refinement,
    ///     any other text is returned unchanged.
    /// </summary>
    public static string? Normalize(string? genre)
    {
        if (string.IsNullOrWhiteSpace(genre)) return null;
        var trimmed = genre.Trim();
        if (int.TryParse(trimmed, NumberStyles.None, CultureInfo.InvariantCulture, out var bareNumber))
            return Find(bareNumber) ?? trimmed;
        if (!trimmed.StartsWith('(')) return trimmed;

        var closingIndex = trimmed.IndexOf(')');
        if (closingIndex < 0 || !int.TryParse(trimmed.AsSpan(1, closingIndex - 1), NumberStyles.None,
                CultureInfo.InvariantCulture, out var number))
            return trimmed;
        var refinement = trimmed[(closingIndex + 1)..].Trim();
        return refinement.Length > 0 ? refinement : Find(number) ?? trimmed;
    }
}
