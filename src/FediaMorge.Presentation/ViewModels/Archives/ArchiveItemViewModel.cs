// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Archives.Helpers;
using FediaMorge.Common.Helpers;
using FediaMorge.Common.Services;
using FediaMorge.Presentation.Helpers;

namespace FediaMorge.Presentation.ViewModels.Archives;

/// <summary>A file or folder row in the archive browser.</summary>
public sealed class ArchiveItemViewModel(ArchiveEntry entry, long folderSize)
{
    public ArchiveEntry Entry => entry;

    public string Name => entry.Name;

    public bool IsFolder => entry.IsDirectory;

    /// <summary>The kind of file, for its icon.</summary>
    public ArchiveItemKind Kind => entry.IsDirectory
        ? ArchiveItemKind.Folder
        : MediaFormats.DetectKind(entry.Name) switch
        {
            MediaKind.Image => ArchiveItemKind.Image,
            MediaKind.Video => ArchiveItemKind.Video,
            MediaKind.Audio or MediaKind.Playlist => ArchiveItemKind.Audio,
            _ => ArchiveFormats.Find(entry.Name) is null ? ArchiveItemKind.File : ArchiveItemKind.Archive
        };

    /// <summary>The file size, or the total size of everything in the folder.</summary>
    public string SizeText => DisplayFormatter.FileSize(entry.IsDirectory ? folderSize : entry.Size);

    /// <summary>Compressed size, empty when the format does not keep it per file.</summary>
    public string PackedText => entry.PackedSize is { } packed && !entry.IsDirectory
        ? DisplayFormatter.FileSize(packed)
        : string.Empty;

    public string ModifiedText => entry.Modified?.LocalDateTime.ToString("g", LocalizationService.Instance.Culture) ??
                                  string.Empty;

    /// <summary>The name, which is what screen readers say for a row.</summary>
    public override string ToString()
    {
        return Name;
    }
}
