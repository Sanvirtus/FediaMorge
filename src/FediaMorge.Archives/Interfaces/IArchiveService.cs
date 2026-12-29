// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Interfaces;

/// <summary>Opens, unpacks and creates archives (ZIP, TAR, TAR.GZ, TAR.BR, GZIP).</summary>
public interface IArchiveService
{
    /// <summary>Formats new archives can be made in, the default first.</summary>
    IReadOnlyList<ArchiveFormat> CreatableFormats { get; }

    /// <summary>Every file extension that opens as an archive.</summary>
    IReadOnlyList<string> Extensions { get; }

    /// <summary>True when <paramref name="path" /> has an archive extension Fedia Morge reads.</summary>
    bool IsArchive(string path);

    /// <summary>Reads the list of files and folders in an archive.</summary>
    Task<ArchiveContents> OpenAsync(string archivePath, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Unpacks the entries in <paramref name="selectedPaths" /> (folders with everything inside them), or the whole
    ///     archive when it is null, into <paramref name="destination" />.
    /// </summary>
    /// <remarks>Without a choice in <paramref name="existingFiles" /> nothing on disk is ever replaced.</remarks>
    Task ExtractAsync(ArchiveContents contents, IReadOnlyCollection<string>? selectedPaths, string destination,
        ExistingFileAction existingFiles = ExistingFileAction.KeepBoth, IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);

    /// <summary>How many of the files that <see cref="ExtractAsync" /> would unpack already exist on disk.</summary>
    Task<int> CountExistingFilesAsync(ArchiveContents contents, IReadOnlyCollection<string>? selectedPaths,
        string destination, CancellationToken cancellationToken = default);

    /// <summary>Unpacks one file into a private temporary folder so it can be opened, and returns its path.</summary>
    Task<string> ExtractForViewingAsync(ArchiveContents contents, string entryPath,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Packs files and folders into a new archive. The archive is written under a temporary name and only
    ///     renamed when it is complete, so a cancelled or failed run leaves nothing behind.
    /// </summary>
    Task CreateAsync(ArchiveCreateOptions options, IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     A folder next to the archive, named after it, that does not exist yet: "photos.zip" → "photos" or "photos
    ///     (2)".
    /// </summary>
    string SuggestExtractFolder(string archivePath);

    /// <summary>An archive path next to the first source, named after it, that does not exist yet.</summary>
    string SuggestArchivePath(IReadOnlyList<string> sources, ArchiveFormat format);

    /// <summary>
    ///     <paramref name="pathWithoutExtension" /> with the format's extension, numbered when that file already exists.
    /// </summary>
    string FreeArchivePath(string pathWithoutExtension, ArchiveFormat format);

    /// <summary>Removes the files unpacked for viewing (called when the app closes).</summary>
    void DeleteViewingFiles();
}
