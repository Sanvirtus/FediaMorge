// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.Helpers.Archives;

/// <summary>Segoe Fluent icons for the files in an archive (used from XAML).</summary>
public static class ArchiveGlyphs
{
    private const string FolderGlyph = "\uE8B7";
    private const string ImageGlyph = "\uEB9F";
    private const string VideoGlyph = "\uE714";
    private const string AudioGlyph = "\uE8D6";
    private const string ArchiveGlyph = "\uF012";
    private const string FileGlyph = "\uE7C3";
    private const string SourceFileGlyph = "\uE8A5";

    /// <summary>The icon of a row in the archive browser.</summary>
    public static string For(ArchiveItemKind kind)
    {
        return kind switch
        {
            ArchiveItemKind.Folder => FolderGlyph,
            ArchiveItemKind.Image => ImageGlyph,
            ArchiveItemKind.Video => VideoGlyph,
            ArchiveItemKind.Audio => AudioGlyph,
            ArchiveItemKind.Archive => ArchiveGlyph,
            _ => FileGlyph
        };
    }

    /// <summary>The icon of a file or folder to pack.</summary>
    public static string ForSource(bool isFolder)
    {
        return isFolder ? FolderGlyph : SourceFileGlyph;
    }
}
