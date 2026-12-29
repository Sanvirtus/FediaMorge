// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Text;

namespace FediaMorge.Music.Helpers.Playlists;

/// <summary>
///     PLS (.pls), the INI-style format most radio stations publish: "[playlist]", then FileN / TitleN / LengthN
///     keys numbered from 1, "NumberOfEntries" and "Version=2".
/// </summary>
public sealed class PlsPlaylistFormat : IPlaylistFormat
{
    private const string SectionHeader = "[playlist]";
    private const string FileKey = "File";
    private const string TitleKey = "Title";
    private const string LengthKey = "Length";
    private const int UnknownLength = -1;
    private const int FormatVersion = 2;

    private static readonly string[] EntryKeys = [FileKey, TitleKey, LengthKey];

    /// <inheritdoc />
    public string DisplayName => "PLS playlist";

    /// <inheritdoc />
    public IReadOnlyList<string> Extensions { get; } = [".pls"];

    /// <inheritdoc />
    public Playlist Read(string content, string? baseDirectory, string fallbackName)
    {
        var playlist = new Playlist { Name = fallbackName };
        foreach (var entryFields in ReadNumberedFields(content).Values)
        {
            if (entryFields.GetValueOrDefault(FileKey) is not { } file ||
                PlaylistLocation.Resolve(file, baseDirectory) is not { } location) continue;
            playlist.Entries.Add(CreateEntry(location, entryFields));
        }

        return playlist;
    }

    /// <inheritdoc />
    public string Write(Playlist playlist)
    {
        var builder = new StringBuilder().AppendLine(SectionHeader);
        for (var position = 0; position < playlist.Entries.Count; position++)
        {
            var entry = playlist.Entries[position];
            var number = position + 1; // PLS numbers entries from 1
            var seconds = entry.DurationSeconds is { } duration ? (int)Math.Round(duration) : UnknownLength;
            builder.AppendLine(FormattableString.Invariant($"{FileKey}{number}={entry.Location}"));
            builder.AppendLine(
                FormattableString.Invariant($"{TitleKey}{number}={PlaylistLocation.JoinArtistAndTitle(entry)}"));
            builder.AppendLine(FormattableString.Invariant($"{LengthKey}{number}={seconds}"));
        }

        builder.AppendLine(FormattableString.Invariant($"NumberOfEntries={playlist.Entries.Count}"));
        builder.AppendLine(FormattableString.Invariant($"Version={FormatVersion}"));
        return builder.ToString();
    }

    /// <summary>Groups "File3=…", "Title3=…" lines by their number, in ascending order.</summary>
    private static SortedDictionary<int, Dictionary<string, string>> ReadNumberedFields(string content)
    {
        var fields = new SortedDictionary<int, Dictionary<string, string>>();
        foreach (var rawLine in content.Split('\n'))
        {
            var line = PlaylistLocation.CleanLine(rawLine);
            var equalsIndex = line.IndexOf('=');
            if (equalsIndex <= 0 ||
                !TrySplitNumberedKey(line[..equalsIndex].Trim(), out var key, out var number)) continue;
            if (!fields.TryGetValue(number, out var entryFields))
                fields[number] = entryFields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            entryFields[key] = line[(equalsIndex + 1)..].Trim();
        }

        return fields;
    }

    /// <summary>Splits "File12" into ("File", 12); only the File, Title and Length keys are recognized.</summary>
    private static bool TrySplitNumberedKey(string fullKey, out string key, out int number)
    {
        foreach (var candidate in EntryKeys)
        {
            if (fullKey.StartsWith(candidate, StringComparison.OrdinalIgnoreCase)
                && int.TryParse(fullKey.AsSpan(candidate.Length), NumberStyles.None, CultureInfo.InvariantCulture,
                    out number))
            {
                key = candidate;
                return true;
            }
        }

        key = string.Empty;
        number = 0;
        return false;
    }

    private static PlaylistEntry CreateEntry(string location, Dictionary<string, string> entryFields)
    {
        var (artist, title) = PlaylistLocation.SplitArtistAndTitle(entryFields.GetValueOrDefault(TitleKey));
        var hasLength = double.TryParse(entryFields.GetValueOrDefault(LengthKey), NumberStyles.Float,
                            CultureInfo.InvariantCulture, out var seconds)
                        && seconds > 0;
        return new PlaylistEntry
            { Location = location, Artist = artist, Title = title, DurationSeconds = hasLength ? seconds : null };
    }
}
