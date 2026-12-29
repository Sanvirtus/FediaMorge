// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Presentation.Helpers;

namespace FediaMorge.Presentation.ViewModels.Music;

/// <summary>One row of the playlist: title, artist/album line, duration and the "now playing" marker.</summary>
public sealed class PlaylistEntryViewModel(PlaylistEntry entry) : ObservableObject
{
    private const string FileGlyph = ""; // music note
    private const string StreamGlyph = ""; // antenna / radio
    private const string PlayingGlyph = ""; // play

    private PlaylistEntry _entry = entry;
    private bool _isCurrent;

    /// <summary>The underlying entry (replaced when tags have been read).</summary>
    public PlaylistEntry Entry
    {
        get => _entry;
        set
        {
            if (!SetProperty(ref _entry, value)) return;
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(Details));
            OnPropertyChanged(nameof(DurationText));
            OnPropertyChanged(nameof(Glyph));
        }
    }

    /// <summary>True while this entry is the one playing.</summary>
    public bool IsCurrent
    {
        get => _isCurrent;
        set
        {
            if (SetProperty(ref _isCurrent, value)) OnPropertyChanged(nameof(Glyph));
        }
    }

    public string Title => Entry.DisplayTitle;

    /// <summary>"Artist · Album", the genre of a stream, or the location as a last resort.</summary>
    public string Details
    {
        get
        {
            var parts = new[] { Entry.Artist, Entry.Album }.Where(part => !string.IsNullOrWhiteSpace(part)).ToList();
            if (parts.Count > 0) return string.Join(" · ", parts);
            return Entry.Kind == PlaylistEntryKind.Stream
                ? Entry.Genre ?? Entry.Location
                : Path.GetFileName(Entry.Location);
        }
    }

    /// <summary>"3:45", or empty for streams and unknown lengths.</summary>
    public string DurationText => Entry.DurationSeconds is { } seconds
        ? DisplayFormatter.Time(TimeSpan.FromSeconds(seconds))
        : string.Empty;

    /// <summary>Play marker for the current entry, otherwise a file or radio icon.</summary>
    public string Glyph => IsCurrent ? PlayingGlyph : Entry.Kind == PlaylistEntryKind.Stream ? StreamGlyph : FileGlyph;

    /// <summary>True when the entry matches every word of <paramref name="search" /> (title, artist, album, genre, file name).</summary>
    public bool Matches(string search)
    {
        var haystack = string.Join(' ', Title, Entry.Artist, Entry.Album, Entry.Genre,
            Path.GetFileName(Entry.Location));
        return search.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .All(word => haystack.Contains(word, StringComparison.CurrentCultureIgnoreCase));
    }
}
